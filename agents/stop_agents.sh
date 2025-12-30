#!/bin/bash

# MangaSensei SPADE Agents Stop Script

echo "=== Stopping MangaSensei SPADE Agents ==="

# Function to stop agent by PID file
stop_agent() {
    local agent_name=$1
    local pid_file="${agent_name}.pid"
    
    if [ -f "$pid_file" ]; then
        local pid=$(cat "$pid_file")
        if kill -0 "$pid" 2>/dev/null; then
            echo "Stopping $agent_name (PID: $pid)..."
            kill "$pid"
            sleep 1
            
            # Force kill if still running
            if kill -0 "$pid" 2>/dev/null; then
                echo "Force stopping $agent_name..."
                kill -9 "$pid"
            fi
        else
            echo "$agent_name was not running"
        fi
        rm -f "$pid_file"
    else
        echo "No PID file found for $agent_name"
    fi
}

# Stop all agents
stop_agent "manager"
stop_agent "analyzer" 
stop_agent "gap_detector"
stop_agent "kata_generator"
stop_agent "validator"

# Also kill any remaining Python processes running our agents
echo "Cleaning up any remaining agent processes..."
pkill -f "analyzer_agent.py"
pkill -f "gap_detector_agent.py"
pkill -f "kata_generator_agent.py"
pkill -f "validator_agent.py"
pkill -f "manager_agent.py"

echo "All agents stopped successfully!"

# Optionally stop XMPP server
read -p "Stop XMPP server (Prosody)? [y/N]: " -n 1 -r
echo
if [[ $REPLY =~ ^[Yy]$ ]]; then
    echo "Stopping Prosody XMPP server..."
    sudo systemctl stop prosody
fi