import asyncio
import json
from typing import Dict, List, Any
from spade.agent import Agent
from spade.behaviour import CyclicBehaviour
from spade.message import Message
from spade.template import Template
from collections import defaultdict, Counter
import logging
from datetime import datetime, timedelta

class GapDetectionBehaviour(CyclicBehaviour):
    def __init__(self):
        super().__init__()
        self.pattern_history = defaultdict(list)
        self.user_profiles = {}

    async def run(self):
        msg = await self.receive(timeout=10)
        if msg:
            try:
                data = json.loads(msg.body)
                gaps = await self.detect_gaps(data)
                
                reply = msg.make_reply()
                reply.body = json.dumps(gaps)
                await self.send(reply)
                
            except Exception as e:
                logging.error(f"Gap detection error: {e}")
                reply = msg.make_reply()
                reply.body = json.dumps({"error": str(e)})
                await self.send(reply)

    async def detect_gaps(self, data: Dict[str, Any]) -> List[Dict[str, Any]]:
        user_id = data.get("userId")
        patterns = data.get("patterns", [])
        language = data.get("language", "csharp")
        
        # Store patterns for historical analysis
        self.pattern_history[user_id].extend(patterns)
        
        # Keep only recent patterns (last 30 days)
        cutoff_date = datetime.now() - timedelta(days=30)
        self.pattern_history[user_id] = [
            p for p in self.pattern_history[user_id] 
            if p.get("timestamp", datetime.now()) > cutoff_date
        ]
        
        gaps = []
        
        # Detect recurring patterns (gaps)
        concept_patterns = defaultdict(list)
        for pattern in self.pattern_history[user_id]:
            concept = pattern.get("concept")
            if concept:
                concept_patterns[concept].append(pattern)
        
        for concept, concept_pattern_list in concept_patterns.items():
            if len(concept_pattern_list) >= 3:  # Recurring pattern threshold
                gap = self.create_gap(user_id, concept, concept_pattern_list, language)
                gaps.append(gap)
        
        return gaps

    def create_gap(self, user_id: str, concept: str, patterns: List[Dict], language: str) -> Dict[str, Any]:
        # Calculate confidence based on pattern frequency and recency
        pattern_count = len(patterns)
        recent_patterns = [p for p in patterns if self.is_recent(p, days=7)]
        
        confidence = min(0.95, 0.5 + (pattern_count * 0.1) + (len(recent_patterns) * 0.15))
        
        # Determine severity
        severity = self.calculate_severity(patterns)
        
        # Get most common pattern type
        pattern_types = [p.get("type") for p in patterns]
        most_common_type = Counter(pattern_types).most_common(1)[0][0]
        
        return {
            "id": f"gap_{user_id}_{concept}_{datetime.now().isoformat()}",
            "userId": user_id,
            "concept": concept,
            "language": language,
            "status": "DETECTED",
            "severity": severity,
            "confidence": confidence,
            "description": f"Recurring {concept} issues detected",
            "evidenceCount": len(patterns),
            "mostCommonPattern": most_common_type,
            "detectedAt": datetime.now().isoformat(),
            "metadata": {
                "patternFrequency": pattern_count,
                "recentOccurrences": len(recent_patterns),
                "avgConfidence": sum(p.get("confidence", 0) for p in patterns) / len(patterns)
            }
        }

    def calculate_severity(self, patterns: List[Dict]) -> str:
        avg_confidence = sum(p.get("confidence", 0) for p in patterns) / len(patterns)
        pattern_count = len(patterns)
        
        if avg_confidence >= 0.8 and pattern_count >= 5:
            return "HIGH"
        elif avg_confidence >= 0.6 and pattern_count >= 3:
            return "MEDIUM"
        else:
            return "LOW"

    def is_recent(self, pattern: Dict, days: int = 7) -> bool:
        pattern_date = pattern.get("timestamp", datetime.now())
        if isinstance(pattern_date, str):
            pattern_date = datetime.fromisoformat(pattern_date)
        
        return (datetime.now() - pattern_date).days <= days

class GapDetectionAgent(Agent):
    async def setup(self):
        logging.info("Gap Detection Agent starting...")
        
        template = Template()
        template.set_metadata("performative", "request")
        template.set_metadata("ontology", "gap-detection")
        
        behaviour = GapDetectionBehaviour()
        self.add_behaviour(behaviour, template)
        
        logging.info("Gap Detection Agent ready")

if __name__ == "__main__":
    import sys
    
    if len(sys.argv) != 3:
        print("Usage: python gap_detector_agent.py <jid> <password>")
        sys.exit(1)
    
    jid = sys.argv[1]
    password = sys.argv[2]
    
    agent = GapDetectionAgent(jid, password)
    agent.start()
    
    try:
        while agent.is_alive():
            asyncio.sleep(1)
    except KeyboardInterrupt:
        agent.stop()