    # Drone Caio - Site de Filmagem Aérea

Site profissional para serviços de filmagem e fotografia aérea com drone DJI Mavic Pro, desenvolvido em ASP.NET Core MVC com C#.

## 🚁 Sobre o Projeto

O **Drone Caio** é um site completo para apresentação de serviços de filmagem aérea, desenvolvido com arquitetura MVC em C# usando ASP.NET Core 8.0. O site apresenta um design moderno e responsivo, focado na experiência do usuário e conversão de leads.

## ✨ Características Principais

- **Design Responsivo**: Compatível com desktop, tablet e mobile
- **Arquitetura MVC**: Estrutura organizada e escalável
- **Interface Moderna**: Design profissional com gradientes e animações
- **Formulários Funcionais**: Contato e solicitação de orçamento
- **Portfólio Interativo**: Galeria com filtros por categoria
- **SEO Otimizado**: Estrutura semântica e meta tags

## 🛠️ Tecnologias Utilizadas

- **Backend**: ASP.NET Core 8.0 MVC
- **Frontend**: HTML5, CSS3, JavaScript, Bootstrap 5
- **Linguagem**: C#
- **Estilização**: CSS customizado com variáveis CSS
- **Ícones**: Font Awesome
- **Fontes**: Google Fonts (Montserrat, Open Sans)

## 📁 Estrutura do Projeto

```
DroneCaio/
├── Controllers/
│   └── HomeController.cs          # Controller principal
├── Models/
│   ├── ContactModel.cs           # Modelo para formulário de contato
│   ├── QuoteModel.cs             # Modelo para formulário de orçamento
│   ├── ServiceModel.cs           # Modelo para serviços
│   └── PortfolioItemModel.cs     # Modelo para itens do portfólio
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml          # Página inicial
│   │   ├── About.cshtml          # Página sobre
│   │   ├── Services.cshtml       # Página de serviços
│   │   ├── Portfolio.cshtml      # Página de portfólio
│   │   ├── Contact.cshtml        # Página de contato
│   │   └── Quote.cshtml          # Página de orçamento
│   └── Shared/
│       └── _Layout.cshtml        # Layout principal
├── wwwroot/
│   ├── css/
│   │   └── site.css              # Estilos customizados
│   ├── images/                   # Imagens do site
│   └── js/                       # Scripts JavaScript
└── Program.cs                    # Configuração da aplicação
```

## 🎨 Páginas Incluídas

### 1. **Página Inicial (Index)**
- Hero section com call-to-action
- Seção de serviços em destaque
- Sobre o piloto com estatísticas
- Portfólio em destaque
- Call-to-action final

### 2. **Sobre (About)**
- História do piloto
- Qualificações e certificações
- Equipamentos utilizados
- Valores e princípios

### 3. **Serviços (Services)**
- Lista completa de serviços
- Processo de trabalho
- Pacotes de preços
- FAQ sobre serviços

### 4. **Portfólio (Portfolio)**
- Galeria de trabalhos
- Filtros por categoria
- Estatísticas de projetos
- Depoimentos de clientes

### 5. **Contato (Contact)**
- Formulário de contato
- Informações de contato
- Área de atendimento       //Área de atendimento na onde aparece na pagina de orçamento    "principais regioes atendidas"
- FAQ sobre contato

### 6. **Orçamento (Quote)**
- Formulário detalhado
- Informações sobre processo
- Pacotes populares
- FAQ sobre orçamento

## 🚀 Como Executar

### Pré-requisitos
- .NET 8.0 SDK
- Visual Studio 2022 ou VS Code

### Passos para execução

1. **Clone ou baixe o projeto**
```bash
cd DroneCaio
```

2. **Restaure as dependências**
```bash
dotnet restore
```

3. **Execute o projeto**
```bash
dotnet run
```

4. **Acesse no navegador**
```
http://localhost:5000
```

## 🎯 Funcionalidades

### ✅ Implementadas
- [x] Design responsivo completo
- [x] Navegação entre páginas
- [x] Formulários de contato e orçamento
- [x] Galeria de portfólio com filtros
- [x] Animações e efeitos visuais
- [x] Botão flutuante do WhatsApp
- [x] Seções de FAQ
- [x] Depoimentos de clientes

### 🔄 Para Implementação Futura
- [ ] Integração com banco de dados
- [ ] Sistema de envio de emails
- [ ] Painel administrativo
- [ ] Blog/notícias
- [ ] Sistema de agendamento online
- [ ] Integração com redes sociais

## 🎨 Paleta de Cores

- **Primária**: #1e3a8a (Azul escuro)
- **Secundária**: #3b82f6 (Azul médio)
- **Accent**: #f97316 (Laranja)
- **Texto**: #334155 (Cinza escuro)
- **Fundo claro**: #f8fafc

## 📱 Responsividade

O site é totalmente responsivo e otimizado para:
- **Desktop**: 1200px+
- **Tablet**: 768px - 1199px
- **Mobile**: 320px - 767px

## 🔧 Personalização

### Alterando Cores
Edite as variáveis CSS no arquivo `wwwroot/css/site.css`:
```css
:root {
    --primary-color: #1e3a8a;
    --secondary-color: #3b82f6;
    --accent-color: #f97316;
    /* ... outras variáveis */
}
```

### Alterando Conteúdo
- **Textos**: Edite os arquivos `.cshtml` em `Views/Home/`
- **Imagens**: Substitua os arquivos em `wwwroot/images/`
- **Dados**: Modifique o `HomeController.cs`

### Adicionando Novas Páginas
1. Crie a action no `HomeController.cs`
2. Adicione a view correspondente em `Views/Home/`
3. Atualize a navegação no `_Layout.cshtml`

## 📞 Informações de Contato (Para Personalizar)

- **Telefone**: (11) 99999-9999
- **Email**: contato@dronecaio.com
- **WhatsApp**: https://wa.me/5511999999999
- **Localização**: São Paulo, SP

## 📄 Licença

Este projeto foi desenvolvido como um site personalizado para serviços de filmagem aérea. Todos os direitos reservados.

## 🤝 Suporte

Para dúvidas sobre implementação ou personalização, consulte a documentação do ASP.NET Core ou entre em contato com o desenvolvedor.

---

**Desenvolvido com ❤️ para Drone Caio**

