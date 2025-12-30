#!/bin/bash

# MangaSensei SPADE Agents Startup Script

echo "=== Starting MangaSensei SPADE Agents ==="

# Check if Python virtual environment exists
if [ ! -d "venv" ]; then
    echo "Creating Python virtual environment..."
    python -m venv venv
fi

# Activate virtual environment
source venv/bin/activate

# Install dependencies
echo "Installing Python dependencies..."
pip install -r requirements.txt

# Check if XMPP server is running (Prosody)
echo "Checking XMPP server..."
if ! pgrep -x "prosody" > /dev/null; then
    echo "Starting Prosody XMPP server..."
    sudo systemctl start prosody
    sleep 2
fi

# Start agents in background
echo "Starting agents..."

# Start Workforce Manager (must be first)
echo "Starting Workforce Manager Agent..."
python src/manager_agent.py manager@localhost manager_pass &
MANAGER_PID=$!
sleep 2

# Start Analyzer Agent
echo "Starting Analyzer Agent..."
python src/analyzer_agent.py analyzer@localhost analyzer_pass &
ANALYZER_PID=$!
sleep 1

# Start Gap Detection Agent
echo "Starting Gap Detection Agent..."
python src/gap_detector_agent.py gap_detector@localhost gap_pass &
GAP_PID=$!
sleep 1

# Start Kata Generator Agent
echo "Starting Kata Generator Agent..."
python src/kata_generator_agent.py kata_generator@localhost kata_pass &
KATA_PID=$!
sleep 1

# Start Execution Validator Agent
echo "Starting Execution Validator Agent..."
python src/validator_agent.py validator@localhost validator_pass &
VALIDATOR_PID=$!
sleep 1

# Save PIDs for cleanup
echo $MANAGER_PID > manager.pid
echo $ANALYZER_PID > analyzer.pid
echo $GAP_PID > gap_detector.pid
echo $KATA_PID > kata_generator.pid
echo $VALIDATOR_PID > validator.pid

echo "All agents started successfully!"
echo "Manager PID: $MANAGER_PID"
echo "Analyzer PID: $ANALYZER_PID"
echo "Gap Detector PID: $GAP_PID"
echo "Kata Generator PID: $KATA_PID"
echo "Validator PID: $VALIDATOR_PID"

echo ""
echo "To stop all agents, run: ./stop_agents.sh"
echo "To check agent status, run: ./check_agents.sh"

# Keep script running to monitor agents
trap 'echo "Stopping all agents..."; kill $MANAGER_PID $ANALYZER_PID $GAP_PID $KATA_PID $VALIDATOR_PID; exit' INT

echo "Agents are running. Press Ctrl+C to stop all agents."
wait