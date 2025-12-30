import asyncio
import json
from typing import Dict, List, Any, Optional
from spade.agent import Agent
from spade.behaviour import CyclicBehaviour, OneShotBehaviour
from spade.message import Message
from spade.template import Template
import logging
from datetime import datetime
import uuid

class WorkflowOrchestrationBehaviour(CyclicBehaviour):
    def __init__(self):
        super().__init__()
        self.agent_registry = {
            "analyzer": None,
            "gap_detector": None,
            "kata_generator": None,
            "validator": None
        }
        self.active_workflows = {}

    async def run(self):
        msg = await self.receive(timeout=10)
        if msg:
            try:
                data = json.loads(msg.body)
                workflow_type = data.get("workflowType")
                
                if workflow_type == "code_analysis":
                    result = await self.execute_analysis_workflow(data)
                elif workflow_type == "kata_generation":
                    result = await self.execute_kata_workflow(data)
                elif workflow_type == "solution_validation":
                    result = await self.execute_validation_workflow(data)
                elif workflow_type == "register_agent":
                    result = await self.register_agent(data)
                else:
                    result = {"error": f"Unknown workflow type: {workflow_type}"}
                
                reply = msg.make_reply()
                reply.body = json.dumps(result)
                await self.send(reply)
                
            except Exception as e:
                logging.error(f"Workflow orchestration error: {e}")
                reply = msg.make_reply()
                reply.body = json.dumps({"error": str(e)})
                await self.send(reply)

    async def execute_analysis_workflow(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """Complete code analysis workflow: Analysis -> Gap Detection"""
        
        workflow_id = str(uuid.uuid4())
        self.active_workflows[workflow_id] = {
            "type": "analysis",
            "status": "running",
            "startTime": datetime.now(),
            "steps": []
        }
        
        try:
            # Step 1: Code Analysis
            analysis_result = await self.call_agent("analyzer", {
                "code": data.get("code"),
                "language": data.get("language"),
                "fileName": data.get("fileName")
            })
            
            if "error" in analysis_result:
                return {"workflowId": workflow_id, "error": analysis_result["error"]}
            
            self.active_workflows[workflow_id]["steps"].append({
                "step": "analysis",
                "status": "completed",
                "result": analysis_result
            })
            
            # Step 2: Gap Detection
            gap_result = await self.call_agent("gap_detector", {
                "userId": data.get("userId"),
                "patterns": analysis_result.get("patterns", []),
                "language": data.get("language")
            })
            
            self.active_workflows[workflow_id]["steps"].append({
                "step": "gap_detection", 
                "status": "completed",
                "result": gap_result
            })
            
            self.active_workflows[workflow_id]["status"] = "completed"
            
            return {
                "workflowId": workflow_id,
                "analysis": analysis_result,
                "gaps": gap_result,
                "status": "completed"
            }
            
        except Exception as e:
            self.active_workflows[workflow_id]["status"] = "failed"
            self.active_workflows[workflow_id]["error"] = str(e)
            return {"workflowId": workflow_id, "error": str(e)}

    async def execute_kata_workflow(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """Kata generation workflow: Gap -> Kata Generation"""
        
        workflow_id = str(uuid.uuid4())
        self.active_workflows[workflow_id] = {
            "type": "kata_generation",
            "status": "running", 
            "startTime": datetime.now(),
            "steps": []
        }
        
        try:
            # Generate kata based on gap
            kata_result = await self.call_agent("kata_generator", {
                "gap": data.get("gap"),
                "userProfile": data.get("userProfile")
            })
            
            self.active_workflows[workflow_id]["steps"].append({
                "step": "kata_generation",
                "status": "completed",
                "result": kata_result
            })
            
            self.active_workflows[workflow_id]["status"] = "completed"
            
            return {
                "workflowId": workflow_id,
                "kata": kata_result,
                "status": "completed"
            }
            
        except Exception as e:
            self.active_workflows[workflow_id]["status"] = "failed"
            return {"workflowId": workflow_id, "error": str(e)}

    async def execute_validation_workflow(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """Solution validation workflow"""
        
        workflow_id = str(uuid.uuid4())
        self.active_workflows[workflow_id] = {
            "type": "validation",
            "status": "running",
            "startTime": datetime.now(),
            "steps": []
        }
        
        try:
            # Validate solution
            validation_result = await self.call_agent("validator", {
                "solutionCode": data.get("solutionCode"),
                "kata": data.get("kata")
            })
            
            self.active_workflows[workflow_id]["steps"].append({
                "step": "validation",
                "status": "completed", 
                "result": validation_result
            })
            
            self.active_workflows[workflow_id]["status"] = "completed"
            
            return {
                "workflowId": workflow_id,
                "validation": validation_result,
                "status": "completed"
            }
            
        except Exception as e:
            self.active_workflows[workflow_id]["status"] = "failed"
            return {"workflowId": workflow_id, "error": str(e)}

    async def call_agent(self, agent_type: str, data: Dict[str, Any]) -> Dict[str, Any]:
        """Call specific agent and wait for response"""
        
        agent_jid = self.agent_registry.get(agent_type)
        if not agent_jid:
            raise Exception(f"Agent {agent_type} not registered")
        
        # Create message
        msg = Message(to=agent_jid)
        msg.set_metadata("performative", "request")
        msg.set_metadata("ontology", self.get_ontology(agent_type))
        msg.body = json.dumps(data)
        
        # Send message
        await self.send(msg)
        
        # Wait for response (with timeout)
        response = await self.receive(timeout=30)
        if not response:
            raise Exception(f"Timeout waiting for {agent_type} response")
        
        return json.loads(response.body)

    def get_ontology(self, agent_type: str) -> str:
        ontologies = {
            "analyzer": "code-analysis",
            "gap_detector": "gap-detection", 
            "kata_generator": "kata-generation",
            "validator": "code-validation"
        }
        return ontologies.get(agent_type, "general")

    async def register_agent(self, data: Dict[str, Any]) -> Dict[str, Any]:
        """Register agent in the workforce"""
        
        agent_type = data.get("agentType")
        agent_jid = data.get("agentJid")
        
        if agent_type in self.agent_registry:
            self.agent_registry[agent_type] = agent_jid
            logging.info(f"Registered {agent_type} agent: {agent_jid}")
            return {"status": "registered", "agentType": agent_type}
        else:
            return {"error": f"Unknown agent type: {agent_type}"}

class HealthCheckBehaviour(CyclicBehaviour):
    """Monitor agent health and workflow status"""
    
    async def run(self):
        await asyncio.sleep(30)  # Check every 30 seconds
        
        # Check active workflows
        current_time = datetime.now()
        for workflow_id, workflow in list(self.agent.get_behaviour("orchestration").active_workflows.items()):
            if workflow["status"] == "running":
                elapsed = (current_time - workflow["startTime"]).total_seconds()
                if elapsed > 300:  # 5 minutes timeout
                    workflow["status"] = "timeout"
                    logging.warning(f"Workflow {workflow_id} timed out")

class WorkforceManagerAgent(Agent):
    async def setup(self):
        logging.info("Workforce Manager Agent starting...")
        
        # Main orchestration behaviour
        orchestration_template = Template()
        orchestration_template.set_metadata("performative", "request")
        orchestration_template.set_metadata("ontology", "workflow")
        
        orchestration_behaviour = WorkflowOrchestrationBehaviour()
        self.add_behaviour(orchestration_behaviour, orchestration_template)
        
        # Health check behaviour
        health_behaviour = HealthCheckBehaviour()
        self.add_behaviour(health_behaviour)
        
        logging.info("Workforce Manager Agent ready")
        
        # Auto-register known agents (if they're running)
        await self.discover_agents()

    async def discover_agents(self):
        """Try to discover and register other agents"""
        
        known_agents = [
            ("analyzer", "analyzer@localhost"),
            ("gap_detector", "gap_detector@localhost"),
            ("kata_generator", "kata_generator@localhost"),
            ("validator", "validator@localhost")
        ]
        
        for agent_type, jid in known_agents:
            try:
                # Try to ping agent
                msg = Message(to=jid)
                msg.set_metadata("performative", "query")
                msg.body = json.dumps({"ping": True})
                
                await self.send(msg)
                
                # If no exception, register it
                orchestration_behaviour = self.get_behaviour("orchestration")
                if orchestration_behaviour:
                    orchestration_behaviour.agent_registry[agent_type] = jid
                    logging.info(f"Auto-discovered {agent_type} agent")
                    
            except Exception:
                logging.debug(f"Agent {agent_type} not available for auto-discovery")

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) != 3:
        print("Usage: python manager_agent.py <jid> <password>")
        sys.exit(1)
    
    jid = sys.argv[1]
    password = sys.argv[2]
    
    agent = WorkforceManagerAgent(jid, password)
    agent.start()
    
    try:
        while agent.is_alive():
            asyncio.sleep(1)
    except KeyboardInterrupt:
        agent.stop()