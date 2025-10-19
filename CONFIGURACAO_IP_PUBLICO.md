# 🌐 Configuração para IP Público

## ✅ **Alterações Realizadas:**

### 1. **Backend Configurado para IP Público:**
- ✅ Alterado de `localhost` para `0.0.0.0:7000`
- ✅ Agora aceita conexões de qualquer IP
- ✅ CORS configurado para aceitar qualquer origem

### 2. **Configurações Aplicadas:**
```csharp
// Program.cs - Linha 183
app.Run("http://0.0.0.0:7000");

// CORS configurado para aceitar qualquer origem
policy.AllowAnyOrigin()
      .AllowAnyHeader()
      .AllowAnyMethod();
```

## 🚀 **Como Executar com IP Público:**

### **Opção 1: Comando Direto**
```bash
cd PessoaCRUD.API
dotnet run
```

### **Opção 2: Especificando URL**
```bash
cd PessoaCRUD.API
dotnet run --urls "http://0.0.0.0:7000"
```

## 🌍 **Acessos Disponíveis:**

### **Local:**
- http://localhost:7000
- http://127.0.0.1:7000

### **Rede Local:**
- http://[SEU_IP_LOCAL]:7000
- Exemplo: http://192.168.1.100:7000

### **IP Público (se configurado):**
- http://[SEU_IP_PUBLICO]:7000

## 🔧 **Descobrir Seu IP:**

### **Windows:**
```bash
ipconfig
```

### **Linux/Mac:**
```bash
ifconfig
# ou
ip addr show
```

## 📱 **Atualizar Frontend:**

Para conectar o frontend ao IP público, atualize o arquivo:
`pessoa-crud-frontend/src/config.js`

```javascript
export const config = {
  API_URL: 'http://[SEU_IP]:7000/api'
};
```

## ⚠️ **Considerações de Segurança:**

### **Para Desenvolvimento:**
- ✅ CORS configurado para aceitar qualquer origem
- ✅ Acesso público habilitado

### **Para Produção:**
- 🔒 Configure firewall adequadamente
- 🔒 Use HTTPS com certificado válido
- 🔒 Configure CORS específico para domínios permitidos
- 🔒 Implemente autenticação mais robusta

## 🎯 **Teste de Conectividade:**

1. **Execute o backend:**
```bash
dotnet run
```

2. **Teste local:**
```bash
curl http://localhost:7000/swagger
```

3. **Teste de rede:**
```bash
curl http://[SEU_IP]:7000/swagger
```

## 🎉 **Sistema Pronto para Acesso Público!**

O backend agora está configurado para aceitar conexões de qualquer IP na porta 7000.

---

**💡 Dica:** Para produção, considere usar um proxy reverso (nginx, IIS) e HTTPS.
