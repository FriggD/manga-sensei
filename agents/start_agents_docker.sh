#!/bin/bash

echo "=== Starting MangaSensei SPADE Agents in Docker ==="

# Wait for XMPP server to be ready
echo "Waiting for XMPP server..."
while ! nc -z ${XMPP_SERVER:-prosody} 5222; do
    sleep 1
done
echo "XMPP server is ready"

# Wait for database to be ready
echo "Waiting for PostgreSQL..."
while ! nc -z ${POSTGRES_HOST:-postgres} 5432; do
    sleep 1
done
echo "PostgreSQL is ready"

# Wait for Redis to be ready
echo "Waiting for Redis..."
while ! nc -z ${REDIS_HOST:-redis} 6379; do
    sleep 1
done
echo "Redis is ready"

# Start agents with proper configuration
echo "Starting agents..."

# Start Workforce Manager (must be first)
echo "Starting Workforce Manager Agent..."
python src/manager_agent.py manager@${XMPP_SERVER:-prosody} manager_pass &
MANAGER_PID=$!
sleep 3

# Start Analyzer Agent
echo "Starting Analyzer Agent..."
python src/analyzer_agent.py analyzer@${XMPP_SERVER:-prosody} analyzer_pass &
ANALYZER_PID=$!
sleep 2

# Start Gap Detection Agent
echo "Starting Gap Detection Agent..."
python src/gap_detector_agent.py gap_detector@${XMPP_SERVER:-prosody} gap_pass &
GAP_PID=$!
sleep 2

# Start Kata Generator Agent
echo "Starting Kata Generator Agent..."
python src/kata_generator_agent.py kata_generator@${XMPP_SERVER:-prosody} kata_pass &
KATA_PID=$!
sleep 2

# Start Execution Validator Agent
echo "Starting Execution Validator Agent..."
python src/validator_agent.py validator@${XMPP_SERVER:-prosody} validator_pass &
VALIDATOR_PID=$!
sleep 2

echo "All agents started successfully!"
echo "Manager PID: $MANAGER_PID"
echo "Analyzer PID: $ANALYZER_PID"
echo "Gap Detector PID: $GAP_PID"
echo "Kata Generator PID: $KATA_PID"
echo "Validator PID: $VALIDATOR_PID"

# Function to handle shutdown
shutdown() {
    echo "Shutting down agents..."
    kill $MANAGER_PID $ANALYZER_PID $GAP_PID $KATA_PID $VALIDATOR_PID
    wait
    exit 0
}

# Trap signals
trap shutdown SIGTERM SIGINT

# Keep container running and monitor agents
while true; do
    # Check if all agents are still running
    if ! kill -0 $MANAGER_PID 2>/dev/null; then
        echo "Manager agent died, restarting..."
        python src/manager_agent.py manager@${XMPP_SERVER:-prosody} manager_pass &
        MANAGER_PID=$!
    fi
    
    if ! kill -0 $ANALYZER_PID 2>/dev/null; then
        echo "Analyzer agent died, restarting..."
        python src/analyzer_agent.py analyzer@${XMPP_SERVER:-prosody} analyzer_pass &
        ANALYZER_PID=$!
    fi
    
    if ! kill -0 $GAP_PID 2>/dev/null; then
        echo "Gap detector agent died, restarting..."
        python src/gap_detector_agent.py gap_detector@${XMPP_SERVER:-prosody} gap_pass &
        GAP_PID=$!
    fi
    
    if ! kill -0 $KATA_PID 2>/dev/null; then
        echo "Kata generator agent died, restarting..."
        python src/kata_generator_agent.py kata_generator@${XMPP_SERVER:-prosody} kata_pass &
        KATA_PID=$!
    fi
    
    if ! kill -0 $VALIDATOR_PID 2>/dev/null; then
        echo "Validator agent died, restarting..."
        python src/validator_agent.py validator@${XMPP_SERVER:-prosody} validator_pass &
        VALIDATOR_PID=$!
    fi
    
    sleep 30
done