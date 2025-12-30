import asyncio
import json
from typing import Dict, List, Any
from spade.agent import Agent
from spade.behaviour import CyclicBehaviour
from spade.message import Message
from spade.template import Template
import tree_sitter
from tree_sitter import Language, Parser
import logging

class CodeAnalysisBehaviour(CyclicBehaviour):
    async def run(self):
        msg = await self.receive(timeout=10)
        if msg:
            try:
                data = json.loads(msg.body)
                analysis_result = await self.analyze_code(data)
                
                # Send result back
                reply = msg.make_reply()
                reply.body = json.dumps(analysis_result)
                await self.send(reply)
                
            except Exception as e:
                logging.error(f"Analysis error: {e}")
                reply = msg.make_reply()
                reply.body = json.dumps({"error": str(e)})
                await self.send(reply)

    async def analyze_code(self, data: Dict[str, Any]) -> Dict[str, Any]:
        code = data.get("code", "")
        language = data.get("language", "csharp")
        file_name = data.get("fileName", "unknown")
        
        patterns = []
        
        if language.lower() == "csharp":
            patterns = self.analyze_csharp(code)
        elif language.lower() == "python":
            patterns = self.analyze_python(code)
        elif language.lower() == "javascript":
            patterns = self.analyze_javascript(code)
        
        return {
            "fileName": file_name,
            "language": language,
            "patterns": patterns,
            "metrics": {
                "totalPatterns": len(patterns),
                "averageConfidence": sum(p.get("confidence", 0) for p in patterns) / max(len(patterns), 1),
                "conceptCounts": self.count_concepts(patterns)
            }
        }

    def analyze_csharp(self, code: str) -> List[Dict[str, Any]]:
        patterns = []
        
        # Async/Await patterns
        if "async" in code and "await" not in code:
            patterns.append({
                "type": "MISSING_AWAIT",
                "concept": "ASYNC_FLOW",
                "confidence": 0.85,
                "description": "Async method without await usage",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        # Exception handling patterns
        if "throw" in code and "try" not in code:
            patterns.append({
                "type": "UNHANDLED_EXCEPTION",
                "concept": "ERROR_HANDLING", 
                "confidence": 0.75,
                "description": "Exception thrown without try-catch",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        # Resource management
        if "new " in code and "using" not in code and "Dispose" not in code:
            patterns.append({
                "type": "RESOURCE_LEAK",
                "concept": "RESOURCE_MANAGEMENT",
                "confidence": 0.70,
                "description": "Resource creation without proper disposal",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        return patterns

    def analyze_python(self, code: str) -> List[Dict[str, Any]]:
        patterns = []
        
        # Exception handling
        if "raise" in code and "try:" not in code:
            patterns.append({
                "type": "UNHANDLED_EXCEPTION",
                "concept": "ERROR_HANDLING",
                "confidence": 0.80,
                "description": "Exception raised without try-except",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        # Resource management
        if "open(" in code and "with " not in code:
            patterns.append({
                "type": "RESOURCE_LEAK",
                "concept": "RESOURCE_MANAGEMENT", 
                "confidence": 0.75,
                "description": "File opened without context manager",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        return patterns

    def analyze_javascript(self, code: str) -> List[Dict[str, Any]]:
        patterns = []
        
        # Async patterns
        if "async" in code and "await" not in code:
            patterns.append({
                "type": "MISSING_AWAIT",
                "concept": "ASYNC_FLOW",
                "confidence": 0.80,
                "description": "Async function without await usage",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        # Error handling
        if "throw" in code and "try" not in code:
            patterns.append({
                "type": "UNHANDLED_EXCEPTION",
                "concept": "ERROR_HANDLING",
                "confidence": 0.75,
                "description": "Exception thrown without try-catch",
                "location": {"startLine": 1, "endLine": 1}
            })
        
        return patterns

    def count_concepts(self, patterns: List[Dict[str, Any]]) -> Dict[str, int]:
        counts = {}
        for pattern in patterns:
            concept = pattern.get("concept", "UNKNOWN")
            counts[concept] = counts.get(concept, 0) + 1
        return counts

class AnalyzerAgent(Agent):
    async def setup(self):
        logging.info("Analyzer Agent starting...")
        
        # Add code analysis behaviour
        template = Template()
        template.set_metadata("performative", "request")
        template.set_metadata("ontology", "code-analysis")
        
        behaviour = CodeAnalysisBehaviour()
        self.add_behaviour(behaviour, template)
        
        logging.info("Analyzer Agent ready")

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) != 3:
        print("Usage: python analyzer_agent.py <jid> <password>")
        sys.exit(1)
    
    jid = sys.argv[1]
    password = sys.argv[2]
    
    agent = AnalyzerAgent(jid, password)
    agent.start()
    
    try:
        while agent.is_alive():
            asyncio.sleep(1)
    except KeyboardInterrupt:
        agent.stop()