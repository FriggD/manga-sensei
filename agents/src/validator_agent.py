import asyncio
import json
from typing import Dict, List, Any
from spade.agent import Agent
from spade.behaviour import CyclicBehaviour
from spade.message import Message
from spade.template import Template
import docker
import tempfile
import os
import logging
from datetime import datetime
import subprocess
import psutil

class ExecutionValidatorBehaviour(CyclicBehaviour):
    def __init__(self):
        super().__init__()
        self.docker_client = None
        try:
            self.docker_client = docker.from_env()
        except Exception as e:
            logging.warning(f"Docker not available: {e}")

    async def run(self):
        msg = await self.receive(timeout=10)
        if msg:
            try:
                data = json.loads(msg.body)
                result = await self.validate_solution(data)
                
                reply = msg.make_reply()
                reply.body = json.dumps(result)
                await self.send(reply)
                
            except Exception as e:
                logging.error(f"Validation error: {e}")
                reply = msg.make_reply()
                reply.body = json.dumps({
                    "error": str(e),
                    "passed": False,
                    "score": 0
                })
                await self.send(reply)

    async def validate_solution(self, data: Dict[str, Any]) -> Dict[str, Any]:
        solution_code = data.get("solutionCode", "")
        kata = data.get("kata", {})
        language = kata.get("language", "csharp")
        tests = kata.get("tests", [])
        
        if self.docker_client:
            return await self.validate_in_docker(solution_code, kata, language, tests)
        else:
            return await self.validate_locally(solution_code, kata, language, tests)

    async def validate_in_docker(self, code: str, kata: Dict, language: str, tests: List) -> Dict[str, Any]:
        """Secure validation using Docker containers"""
        
        container_image = self.get_container_image(language)
        
        try:
            # Create temporary directory for code
            with tempfile.TemporaryDirectory() as temp_dir:
                code_file = self.create_code_file(code, kata, language, temp_dir)
                
                # Run container with resource limits
                container = self.docker_client.containers.run(
                    container_image,
                    command=self.get_execution_command(language, code_file),
                    volumes={temp_dir: {'bind': '/workspace', 'mode': 'ro'}},
                    working_dir='/workspace',
                    mem_limit='512m',
                    cpu_quota=50000,  # 0.5 CPU
                    network_disabled=True,
                    remove=True,
                    detach=True,
                    timeout=60
                )
                
                # Wait for execution
                result = container.wait(timeout=60)
                logs = container.logs().decode('utf-8')
                
                return self.parse_execution_result(result, logs, tests)
                
        except docker.errors.ContainerError as e:
            return {
                "passed": False,
                "score": 0,
                "error": f"Container execution failed: {e}",
                "executionTime": 0,
                "testResults": []
            }
        except Exception as e:
            return {
                "passed": False,
                "score": 0,
                "error": f"Validation failed: {e}",
                "executionTime": 0,
                "testResults": []
            }

    async def validate_locally(self, code: str, kata: Dict, language: str, tests: List) -> Dict[str, Any]:
        """Fallback local validation (less secure)"""
        
        try:
            with tempfile.TemporaryDirectory() as temp_dir:
                code_file = self.create_code_file(code, kata, language, temp_dir)
                
                start_time = datetime.now()
                
                # Execute with timeout and resource limits
                process = await asyncio.create_subprocess_exec(
                    *self.get_local_command(language, code_file),
                    stdout=asyncio.subprocess.PIPE,
                    stderr=asyncio.subprocess.PIPE,
                    cwd=temp_dir
                )
                
                try:
                    stdout, stderr = await asyncio.wait_for(
                        process.communicate(), 
                        timeout=60
                    )
                    
                    execution_time = (datetime.now() - start_time).total_seconds()
                    
                    return self.parse_local_result(
                        process.returncode, 
                        stdout.decode(), 
                        stderr.decode(), 
                        tests, 
                        execution_time
                    )
                    
                except asyncio.TimeoutError:
                    process.kill()
                    return {
                        "passed": False,
                        "score": 0,
                        "error": "Execution timeout (60 seconds)",
                        "executionTime": 60,
                        "testResults": []
                    }
                    
        except Exception as e:
            return {
                "passed": False,
                "score": 0,
                "error": f"Local validation failed: {e}",
                "executionTime": 0,
                "testResults": []
            }

    def get_container_image(self, language: str) -> str:
        images = {
            "csharp": "mcr.microsoft.com/dotnet/sdk:8.0",
            "python": "python:3.11-slim",
            "javascript": "node:18-alpine"
        }
        return images.get(language.lower(), "ubuntu:22.04")

    def create_code_file(self, code: str, kata: Dict, language: str, temp_dir: str) -> str:
        if language.lower() == "csharp":
            return self.create_csharp_project(code, kata, temp_dir)
        elif language.lower() == "python":
            return self.create_python_file(code, kata, temp_dir)
        elif language.lower() == "javascript":
            return self.create_javascript_file(code, kata, temp_dir)
        
        return ""

    def create_csharp_project(self, code: str, kata: Dict, temp_dir: str) -> str:
        # Create simple console app
        program_content = f"""
using System;
using System.Threading.Tasks;
using System.Net.Http;
using System.IO;

{code}

class Program
{{
    static async Task Main(string[] args)
    {{
        try
        {{
            // Basic test execution
            Console.WriteLine("Code compiled successfully");
        }}
        catch (Exception ex)
        {{
            Console.WriteLine($"Error: {{ex.Message}}");
        }}
    }}
}}
"""
        
        program_file = os.path.join(temp_dir, "Program.cs")
        with open(program_file, 'w') as f:
            f.write(program_content)
        
        # Create project file
        csproj_content = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
</Project>"""
        
        csproj_file = os.path.join(temp_dir, "TestProject.csproj")
        with open(csproj_file, 'w') as f:
            f.write(csproj_content)
        
        return "TestProject.csproj"

    def create_python_file(self, code: str, kata: Dict, temp_dir: str) -> str:
        content = f"""
{code}

if __name__ == "__main__":
    try:
        print("Code executed successfully")
    except Exception as e:
        print(f"Error: {{e}}")
"""
        
        file_path = os.path.join(temp_dir, "solution.py")
        with open(file_path, 'w') as f:
            f.write(content)
        
        return "solution.py"

    def create_javascript_file(self, code: str, kata: Dict, temp_dir: str) -> str:
        content = f"""
{code}

try {{
    console.log("Code executed successfully");
}} catch (error) {{
    console.log(`Error: ${{error.message}}`);
}}
"""
        
        file_path = os.path.join(temp_dir, "solution.js")
        with open(file_path, 'w') as f:
            f.write(content)
        
        return "solution.js"

    def get_execution_command(self, language: str, code_file: str) -> List[str]:
        commands = {
            "csharp": ["dotnet", "run", "--project", code_file],
            "python": ["python", code_file],
            "javascript": ["node", code_file]
        }
        return commands.get(language.lower(), ["echo", "Unsupported language"])

    def get_local_command(self, language: str, code_file: str) -> List[str]:
        return self.get_execution_command(language, code_file)

    def parse_execution_result(self, result: Dict, logs: str, tests: List) -> Dict[str, Any]:
        success = result.get('StatusCode', 1) == 0
        
        return {
            "passed": success and "Error:" not in logs,
            "score": 100 if success and "Error:" not in logs else 0,
            "executionTime": 1.0,  # Approximate
            "feedback": logs,
            "testResults": [
                {
                    "name": "Compilation/Execution",
                    "passed": success,
                    "output": logs,
                    "expected": "Successful execution"
                }
            ]
        }

    def parse_local_result(self, return_code: int, stdout: str, stderr: str, tests: List, exec_time: float) -> Dict[str, Any]:
        success = return_code == 0 and not stderr
        
        return {
            "passed": success,
            "score": 100 if success else 0,
            "executionTime": exec_time,
            "feedback": stdout if success else stderr,
            "testResults": [
                {
                    "name": "Execution Test",
                    "passed": success,
                    "output": stdout,
                    "error": stderr if stderr else None
                }
            ]
        }

class ExecutionValidatorAgent(Agent):
    async def setup(self):
        logging.info("Execution Validator Agent starting...")
        
        template = Template()
        template.set_metadata("performative", "request")
        template.set_metadata("ontology", "code-validation")
        
        behaviour = ExecutionValidatorBehaviour()
        self.add_behaviour(behaviour, template)
        
        logging.info("Execution Validator Agent ready")

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) != 3:
        print("Usage: python validator_agent.py <jid> <password>")
        sys.exit(1)
    
    jid = sys.argv[1]
    password = sys.argv[2]
    
    agent = ExecutionValidatorAgent(jid, password)
    agent.start()
    
    try:
        while agent.is_alive():
            asyncio.sleep(1)
    except KeyboardInterrupt:
        agent.stop()