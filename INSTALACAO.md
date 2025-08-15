# 🚀 Guia de Instalação - Drone Caio

Este guia fornece instruções detalhadas para instalar e configurar o site Drone Caio em diferentes ambientes.

## 📋 Pré-requisitos

### Sistema Operacional
- Windows 10/11, macOS, ou Linux (Ubuntu 20.04+)

### Software Necessário
- **.NET 8.0 SDK** - [Download aqui](https://dotnet.microsoft.com/download/dotnet/8.0)
- **Editor de código** (recomendado):
  - Visual Studio 2022 Community (Windows/Mac)
  - Visual Studio Code (multiplataforma)
  - JetBrains Rider

### Verificação da Instalação
Abra o terminal/prompt de comando e execute:
```bash
dotnet --version
```
Deve retornar a versão 8.0.x ou superior.

## 📦 Instalação

### Método 1: Usando Visual Studio

1. **Abra o Visual Studio 2022**
2. **Selecione "Abrir um projeto ou solução"**
3. **Navegue até a pasta do projeto e selecione `DroneCaio.csproj`**
4. **Aguarde o Visual Studio restaurar as dependências automaticamente**
5. **Pressione F5 ou clique em "Iniciar" para executar**

### Método 2: Usando Linha de Comando

1. **Abra o terminal/prompt de comando**
2. **Navegue até a pasta do projeto:**
```bash
cd caminho/para/DroneCaio
```

3. **Restaure as dependências:**
```bash
dotnet restore
```

4. **Compile o projeto:**
```bash
dotnet build
```

5. **Execute o projeto:**
```bash
dotnet run
```

6. **Acesse no navegador:**
```
http://localhost:5000
```

## 🔧 Configuração

### Configurações Básicas

#### 1. Personalizando Informações de Contato

Edite o arquivo `Controllers/HomeController.cs` e atualize:
- Números de telefone
- Endereços de email
- Links do WhatsApp
- Informações de localização

#### 2. Alterando Imagens

Substitua as imagens na pasta `wwwroot/images/`:
- `mavic_pro_hero.jpg` - Imagem principal do drone
- `cidade_por_do_sol.jpg` - Imagem do portfólio 1
- `paisagem_montanha.jpg` - Imagem do portfólio 2
- `paisagem_rio.jpg` - Imagem do portfólio 3
- `paisagem_abstrata.jpg` - Imagem do portfólio 4

#### 3. Personalizando Cores e Estilo

Edite o arquivo `wwwroot/css/site.css` e modifique as variáveis CSS:
```css
:root {
    --primary-color: #1e3a8a;      /* Cor primária */
    --secondary-color: #3b82f6;    /* Cor secundária */
    --accent-color: #f97316;       /* Cor de destaque */
    --dark-color: #334155;         /* Cor do texto */
    --light-color: #f8fafc;        /* Cor de fundo claro */
}
```

## 🌐 Publicação

### Publicação Local (Desenvolvimento)

Para executar em modo de desenvolvimento:
```bash
dotnet run --environment Development
```

### Publicação para Produção

#### 1. Compilação para Produção
```bash
dotnet publish -c Release -o ./publish
```

#### 2. Configuração para IIS (Windows)

1. **Instale o ASP.NET Core Hosting Bundle**
2. **Copie os arquivos da pasta `publish` para o servidor**
3. **Configure o IIS para apontar para a pasta publicada**
4. **Certifique-se de que o Application Pool está configurado para "No Managed Code"**

#### 3. Configuração para Linux (Ubuntu)

1. **Instale o .NET Runtime:**
```bash
sudo apt-get update
sudo apt-get install -y aspnetcore-runtime-8.0
```

2. **Configure o Nginx como proxy reverso:**
```nginx
server {
    listen 80;
    server_name seu-dominio.com;
    
    location / {
        proxy_pass http://localhost:5000;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_cache_bypass $http_upgrade;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }
}
```

3. **Execute a aplicação:**
```bash
dotnet DroneCaio.dll
```

## 🔒 Configurações de Segurança

### Para Produção

1. **Configure HTTPS:**
```csharp
// No Program.cs
app.UseHttpsRedirection();
```

2. **Configure Headers de Segurança:**
```csharp
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    await next();
});
```

## 📧 Configuração de Email (Opcional)

Para implementar o envio de emails dos formulários:

1. **Instale o pacote NuGet:**
```bash
dotnet add package MailKit
```

2. **Configure no `appsettings.json`:**
```json
{
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "seu-email@gmail.com",
    "SenderPassword": "sua-senha-app"
  }
}
```

## 🗄️ Configuração de Banco de Dados (Opcional)

Para adicionar persistência de dados:

1. **Instale o Entity Framework:**
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
```

2. **Configure a connection string no `appsettings.json`:**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DroneCaioDB;Trusted_Connection=true;"
  }
}
```

## 🐛 Solução de Problemas

### Erro: "dotnet command not found"
- Verifique se o .NET SDK está instalado corretamente
- Reinicie o terminal após a instalação

### Erro: "Port 5000 already in use"
- Execute em uma porta diferente:
```bash
dotnet run --urls="http://localhost:5001"
```

### Erro: "Unable to bind to https://localhost:5001"
- Execute apenas em HTTP para desenvolvimento:
```bash
dotnet run --urls="http://localhost:5000"
```

### Imagens não carregam
- Verifique se as imagens estão na pasta `wwwroot/images/`
- Certifique-se de que os nomes dos arquivos correspondem aos usados no código

## 📞 Suporte

Para problemas técnicos:
1. Verifique os logs de erro no console
2. Consulte a documentação oficial do ASP.NET Core
3. Verifique se todas as dependências estão instaladas

## 🔄 Atualizações

Para atualizar o projeto:
1. Faça backup dos arquivos personalizados
2. Substitua os arquivos do projeto
3. Restaure suas personalizações
4. Teste todas as funcionalidades

---

**✅ Instalação concluída com sucesso!**

Agora você pode acessar o site em `http://localhost:5000` e começar a personalizar conforme suas necessidades.

