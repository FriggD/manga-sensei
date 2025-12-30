import asyncio
import json
from typing import Dict, List, Any
from spade.agent import Agent
from spade.behaviour import CyclicBehaviour
from spade.message import Message
from spade.template import Template
import logging
from datetime import datetime
import uuid

class KataGenerationBehaviour(CyclicBehaviour):
    def __init__(self):
        super().__init__()
        self.kata_templates = self.load_kata_templates()

    async def run(self):
        msg = await self.receive(timeout=10)
        if msg:
            try:
                data = json.loads(msg.body)
                kata = await self.generate_kata(data)
                
                reply = msg.make_reply()
                reply.body = json.dumps(kata)
                await self.send(reply)
                
            except Exception as e:
                logging.error(f"Kata generation error: {e}")
                reply = msg.make_reply()
                reply.body = json.dumps({"error": str(e)})
                await self.send(reply)

    async def generate_kata(self, data: Dict[str, Any]) -> Dict[str, Any]:
        gap = data.get("gap", {})
        user_profile = data.get("userProfile", {})
        
        concept = gap.get("concept", "GENERAL_PROGRAMMING")
        language = gap.get("language", "csharp")
        difficulty = self.determine_difficulty(gap, user_profile)
        
        template = self.select_template(concept, language, difficulty)
        kata = self.customize_kata(template, gap, user_profile)
        
        return kata

    def determine_difficulty(self, gap: Dict, user_profile: Dict) -> str:
        gap_severity = gap.get("severity", "MEDIUM")
        user_mastery = user_profile.get("conceptMasteries", {})
        concept = gap.get("concept")
        
        mastery_level = user_mastery.get(concept, 0.5)
        
        if gap_severity == "HIGH" or mastery_level < 0.3:
            return "BEGINNER"
        elif gap_severity == "MEDIUM" or mastery_level < 0.7:
            return "INTERMEDIATE"
        else:
            return "ADVANCED"

    def select_template(self, concept: str, language: str, difficulty: str) -> Dict[str, Any]:
        templates = self.kata_templates.get(concept, {}).get(language, {})
        difficulty_templates = templates.get(difficulty, templates.get("BEGINNER", []))
        
        if not difficulty_templates:
            return self.get_default_template(concept, language)
        
        # Select first template for simplicity (could be randomized)
        return difficulty_templates[0]

    def customize_kata(self, template: Dict, gap: Dict, user_profile: Dict) -> Dict[str, Any]:
        kata_id = str(uuid.uuid4())
        
        # Customize based on gap specifics
        most_common_pattern = gap.get("mostCommonPattern", "")
        evidence_count = gap.get("evidenceCount", 0)
        
        customized_description = template["description"].format(
            pattern=most_common_pattern,
            count=evidence_count
        )
        
        return {
            "id": kata_id,
            "title": template["title"],
            "description": customized_description,
            "targetConcept": gap.get("concept"),
            "language": gap.get("language"),
            "difficulty": template["difficulty"],
            "template": template["template"],
            "solution": template["solution"],
            "hints": template["hints"],
            "createdFor": gap.get("userId"),
            "gapId": gap.get("id"),
            "tests": self.generate_tests(template),
            "createdAt": datetime.now().isoformat(),
            "metadata": {
                "gapSeverity": gap.get("severity"),
                "userMastery": user_profile.get("conceptMasteries", {}).get(gap.get("concept"), 0.5),
                "templateId": template["id"]
            }
        }

    def generate_tests(self, template: Dict) -> List[Dict[str, Any]]:
        base_tests = template.get("tests", [])
        
        tests = []
        for i, test in enumerate(base_tests):
            tests.append({
                "id": str(uuid.uuid4()),
                "name": f"Test_{i+1}",
                "input": test.get("input", {}),
                "expectedOutput": test.get("expected"),
                "testCode": test.get("code", ""),
                "isHidden": test.get("hidden", False)
            })
        
        return tests

    def load_kata_templates(self) -> Dict[str, Any]:
        return {
            "ASYNC_FLOW": {
                "csharp": {
                    "BEGINNER": [{
                        "id": "async_basic_csharp",
                        "title": "Fix Async Method",
                        "description": "You have an async method that's not using await properly. Fix the {pattern} pattern that occurred {count} times.",
                        "difficulty": "BEGINNER",
                        "template": """public async Task<string> GetDataAsync()
{
    // TODO: Fix this method to properly use await
    var client = new HttpClient();
    var response = client.GetStringAsync("https://api.example.com");
    return response;
}""",
                        "solution": """public async Task<string> GetDataAsync()
{
    using var client = new HttpClient();
    var response = await client.GetStringAsync("https://api.example.com");
    return response;
}""",
                        "hints": [
                            "Add 'await' before the async operation",
                            "Consider using 'using' for proper resource disposal"
                        ],
                        "tests": [
                            {
                                "input": {},
                                "expected": "Method should compile and use await",
                                "code": "// Test compilation and await usage"
                            }
                        ]
                    }]
                }
            },
            "ERROR_HANDLING": {
                "csharp": {
                    "BEGINNER": [{
                        "id": "exception_basic_csharp",
                        "title": "Add Exception Handling",
                        "description": "Add proper exception handling to prevent {pattern} issues that occurred {count} times.",
                        "difficulty": "BEGINNER",
                        "template": """public void ProcessFile(string filePath)
{
    // TODO: Add proper exception handling
    var content = File.ReadAllText(filePath);
    Console.WriteLine(content.ToUpper());
}""",
                        "solution": """public void ProcessFile(string filePath)
{
    try
    {
        var content = File.ReadAllText(filePath);
        Console.WriteLine(content.ToUpper());
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"File not found: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error processing file: {ex.Message}");
    }
}""",
                        "hints": [
                            "Use try-catch blocks",
                            "Handle specific exceptions first",
                            "Always handle the general Exception case"
                        ],
                        "tests": [
                            {
                                "input": {"filePath": "nonexistent.txt"},
                                "expected": "Should handle FileNotFoundException",
                                "code": "// Test exception handling"
                            }
                        ]
                    }]
                }
            }
        }

    def get_default_template(self, concept: str, language: str) -> Dict[str, Any]:
        return {
            "id": "default_template",
            "title": f"Practice {concept}",
            "description": f"Practice {concept} concepts in {language}",
            "difficulty": "BEGINNER",
            "template": f"// TODO: Implement {concept} solution",
            "solution": f"// Solution for {concept}",
            "hints": [f"Focus on {concept} best practices"],
            "tests": []
        }

class KataGeneratorAgent(Agent):
    async def setup(self):
        logging.info("Kata Generator Agent starting...")
        
        template = Template()
        template.set_metadata("performative", "request")
        template.set_metadata("ontology", "kata-generation")
        
        behaviour = KataGenerationBehaviour()
        self.add_behaviour(behaviour, template)
        
        logging.info("Kata Generator Agent ready")

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) != 3:
        print("Usage: python kata_generator_agent.py <jid> <password>")
        sys.exit(1)
    
    jid = sys.argv[1]
    password = sys.argv[2]
    
    agent = KataGeneratorAgent(jid, password)
    agent.start()
    
    try:
        while agent.is_alive():
            asyncio.sleep(1)
    except KeyboardInterrupt:
        agent.stop()