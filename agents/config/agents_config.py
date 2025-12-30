# MangaSensei SPADE Agents Configuration

# XMPP Server Configuration
XMPP_SERVER = "localhost"
XMPP_PORT = 5222
XMPP_DOMAIN = "localhost"

# Agent Credentials
AGENTS = {
    "manager": {
        "jid": "manager@localhost",
        "password": "manager_pass",
        "class": "WorkforceManagerAgent"
    },
    "analyzer": {
        "jid": "analyzer@localhost", 
        "password": "analyzer_pass",
        "class": "AnalyzerAgent"
    },
    "gap_detector": {
        "jid": "gap_detector@localhost",
        "password": "gap_pass",
        "class": "GapDetectionAgent"
    },
    "kata_generator": {
        "jid": "kata_generator@localhost",
        "password": "kata_pass", 
        "class": "KataGeneratorAgent"
    },
    "validator": {
        "jid": "validator@localhost",
        "password": "validator_pass",
        "class": "ExecutionValidatorAgent"
    }
}

# Database Configuration
DATABASE_CONFIG = {
    "postgresql": {
        "host": "localhost",
        "port": 5432,
        "database": "mangasensei",
        "username": "postgres",
        "password": "postgres"
    },
    "redis": {
        "host": "localhost",
        "port": 6379,
        "db": 0
    }
}

# Logging Configuration
LOGGING_CONFIG = {
    "level": "INFO",
    "format": "%(asctime)s - %(name)s - %(levelname)s - %(message)s",
    "file": "agents.log"
}

# Performance Limits
PERFORMANCE_LIMITS = {
    "max_concurrent_workflows": 10,
    "workflow_timeout_seconds": 300,
    "agent_response_timeout": 30,
    "max_memory_mb": 512,
    "max_cpu_percent": 50
}