# Deployment - MangaSensei

## 🚀 Guias de Deploy

### **Deploy Rápido**
```bash
# 1. Configure ambiente
cat > .env << EOF
OPENAI_API_KEY=sua_chave_aqui
POSTGRES_PASSWORD=senha_segura
REDIS_PASSWORD=senha_segura
JWT_SECRET=jwt_secret_aqui
EOF

# 2. Execute deploy
chmod +x deploy.sh
./deploy.sh deploy

# 3. Verifique status
./deploy.sh status
```

### **Arquivos de Deploy**
- [`deploy.sh`](../deploy.sh) - Script principal de deploy
- [`docker-compose.prod.yml`](../docker-compose.prod.yml) - Stack de produção
- [`docker-compose.yml`](../docker-compose.yml) - Stack de desenvolvimento

### **Configurações**
- [`src/MangaSensei.Api/appsettings.Production.json`](../src/MangaSensei.Api/appsettings.Production.json) - Configuração de produção
- [`agents/config/agents_config.py`](../agents/config/agents_config.py) - Configuração dos agentes SPADE

### **Monitoramento**
- **Prometheus**: http://localhost:9090
- **Grafana**: https://localhost/monitoring
- **API Health**: https://localhost/health

### **Scripts de Manutenção**
```bash
# Parar sistema
./deploy.sh stop

# Ver logs
./deploy.sh logs [service]

# Status dos serviços
./deploy.sh status
```

Para detalhes completos, consulte o [README da Fase 4](../docs/phases/README_PHASE4.md).