# 🎨 Sistema de Alternância de Tema (Light/Dark Mode)
## Documentação Completa

---

## 📋 Conteúdo

1. [Visão Geral](#visão-geral)
2. [Arquitetura](#arquitetura)
3. [Características](#características)
4. [Como Usar](#como-usar)
5. [API JavaScript](#api-javascript)
6. [Integração com Componentes](#integração-com-componentes)
7. [Personalização](#personalização)
8. [Troubleshooting](#troubleshooting)

---

## Visão Geral

Um sistema moderno e completo de alternância de tema (Light/Dark Mode) integrado ao projeto Razor Pages EPI SafeStore. O sistema oferece:

- ✅ Alternância suave entre temas claro e escuro
- ✅ Persistência de preferência do usuário
- ✅ Detecção automática de preferência do sistema
- ✅ Sem "flash" de tema ao carregar
- ✅ Responsivo em todos os dispositivos
- ✅ API JavaScript para controle programático
- ✅ Eventos customizados para integração
- ✅ Acessibilidade (prefers-reduced-motion)

---

## Arquitetura

### Camadas de Implementação

```
┌─────────────────────────────────────────────────────┐
│  Página Razor (HTML)                                │
│  - Layout.cshtml com botão de tema                  │
└─────────────────────────────────────────────────────┘
						↓
┌─────────────────────────────────────────────────────┐
│  CSS Variáveis (theme.css)                          │
│  - Definições de cores por tema                     │
│  - Media queries para preferência do sistema        │
└─────────────────────────────────────────────────────┘
						↓
┌─────────────────────────────────────────────────────┐
│  JavaScript Controller (theme-switcher.js)         │
│  - Gerencia estado do tema                          │
│  - Persistência em localStorage                     │
│  - Aplicação rápida para evitar flash               │
└─────────────────────────────────────────────────────┘
```

### Fluxo de Inicialização

```
Página Carrega
	↓
Script Inline Aplica Tema Rápido (antes do CSS)
	↓
CSS é Renderizado com Tema Correto (zero flash)
	↓
Script theme-switcher.js Carrega
	↓
Botão de Tema é Inicializado
	↓
Pronto para Uso
```

---

## Características

### 1. Temas Disponíveis

#### Modo Claro (Light)
- Fundo: Branco/Cinza claro
- Navbar: Gradiente laranja (original)
- Texto: Preto/Cinza escuro
- Cards: Branco com sombra leve
- Footer: Preto com borda laranja

#### Modo Escuro (Dark)
- Fundo: Muito escuro/Cinza escuro
- Navbar: Gradiente laranja escuro
- Texto: Branco/Cinza claro
- Cards: Cinza escuro com sombra apropriada
- Footer: Muito escuro com borda laranja

### 2. Componentes com Suporte

- ✅ Navbar
- ✅ Cards
- ✅ Botões
- ✅ Inputs/Forms
- ✅ Footer
- ✅ Listas
- ✅ Tables
- ✅ Badges
- ✅ Alerts
- ✅ Menu Mobile
- ✅ ScrollBar

### 3. Persistência

- **localStorage**: Preferência do usuário é salva
- **Chave**: `epi-safest ore-theme`
- **Valores**: `'light'` ou `'dark'`
- **Fallback**: Se localStorage falhar, usa preferência do sistema

### 4. Detecção Automática

- Detecta preferência do sistema via `prefers-color-scheme`
- Respeita configuração de acessibilidade do SO
- Atualiza em tempo real se o usuário mudar a preferência do sistema

---

## Como Usar

### 1. No Projeto (Já Integrado)

O sistema está totalmente integrado. Basta usar normalmente:

#### Para Usuários Finais
- Clique no botão com ícone de lua/sol no navbar
- O tema alternará entre claro e escuro
- A preferência será salva automaticamente

#### Para Desenvolvedores

**Adicionar novo elemento com suporte a tema:**

```html
<!-- Use variáveis CSS do tema -->
<div style="background-color: var(--bg-primary); color: var(--text-primary);">
	Conteúdo com tema automático
</div>
```

**Adicionar novo componente CSS:**

```css
.meu-componente {
	background-color: var(--bg-tertiary);
	color: var(--text-primary);
	border-color: var(--border-color);
	transition: all var(--transition-speed) var(--transition-timing);
}
```

### 2. Controle via JavaScript

```javascript
// Obtém o tema atual
const current = window.themeSwitcher.getCurrentTheme();
console.log(current); // 'light' ou 'dark'

// Alterna tema
window.themeSwitcher.toggleTheme();

// Define tema específico
window.themeSwitcher.setTheme('dark');
window.themeSwitcher.setTheme('light');

// Verifica modo
if (window.themeSwitcher.isDarkMode()) {
	console.log('Modo escuro ativo');
}

if (window.themeSwitcher.isLightMode()) {
	console.log('Modo claro ativo');
}

// Limpa preferência (volta para preferência do sistema)
window.themeSwitcher.clearSavedTheme();
```

### 3. Ouvir Mudanças de Tema

```javascript
// Listener para mudanças de tema
document.addEventListener('themechange', (event) => {
	const novoTema = event.detail.theme;
	console.log(`Tema alterado para: ${novoTema}`);

	// Fazer algo em resposta à mudança
	if (novoTema === 'dark') {
		// Executar ação para modo escuro
	}
});
```

### 4. No Console (Dev Tools)

```javascript
// No console (F12)

// Ver tema atual
window.themeSwitcher.getCurrentTheme()

// Alternar
window.themeSwitcher.toggleTheme()

// Definir especifico
window.themeSwitcher.setTheme('dark')

// Verificar localStorage
localStorage.getItem('epi-safest ore-theme')
```

---

## API JavaScript

### Métodos Públicos

#### `getCurrentTheme()`
Retorna o tema atual.

```javascript
const theme = window.themeSwitcher.getCurrentTheme();
// Retorna: 'light' ou 'dark'
```

#### `setTheme(theme, save = true)`
Define o tema atual.

```javascript
window.themeSwitcher.setTheme('dark');
window.themeSwitcher.setTheme('light', false); // Não salva
```

#### `toggleTheme()`
Alterna entre tema claro e escuro.

```javascript
window.themeSwitcher.toggleTheme();
```

#### `isDarkMode()`
Verifica se modo escuro está ativo.

```javascript
if (window.themeSwitcher.isDarkMode()) {
	console.log('Modo escuro');
}
```

#### `isLightMode()`
Verifica se modo claro está ativo.

```javascript
if (window.themeSwitcher.isLightMode()) {
	console.log('Modo claro');
}
```

#### `clearSavedTheme()`
Remove a preferência salva (volta para preferência do sistema).

```javascript
window.themeSwitcher.clearSavedTheme();
```

### Eventos Customizados

#### `themechange`
Disparado quando o tema é alterado.

```javascript
document.addEventListener('themechange', (event) => {
	console.log('Novo tema:', event.detail.theme);
});
```

---

## Integração com Componentes

### Para Componentes Bootstrap

O sistema já está integrado com Bootstrap. Todos os componentes Bootstrap (buttons, cards, alerts, etc) funcionarão automaticamente com os temas.

### Para Componentes Customizados

#### Exemplo 1: Card Customizado

```html
<div class="card">
	<div class="card-body">
		<h5 class="card-title">Meu Card</h5>
		<p class="card-text">Conteúdo</p>
	</div>
</div>
```

O card usará automaticamente as variáveis CSS:
- Fundo: `var(--card-bg)`
- Cor: `var(--text-primary)`
- Sombra: `var(--card-shadow)`

#### Exemplo 2: Componente Customizado

```html
<div class="meu-componente">
	Conteúdo
</div>

<style>
.meu-componente {
	background-color: var(--bg-primary);
	color: var(--text-primary);
	border: 1px solid var(--border-color);
	padding: 20px;
	border-radius: 8px;
	transition: all var(--transition-speed) var(--transition-timing);
}
</style>
```

### Exemplo 3: Condicional com JavaScript

```javascript
document.addEventListener('themechange', (event) => {
	const isDark = event.detail.theme === 'dark';

	const elemento = document.getElementById('meuElemento');
	if (isDark) {
		elemento.classList.add('tema-escuro');
	} else {
		elemento.classList.remove('tema-escuro');
	}
});
```

---

## Personalização

### Modificar Cores de um Tema

No arquivo `wwwroot/css/theme.css`, modifique as variáveis:

```css
/* Para Modo Claro */
:root {
	--primary-color: #ff6600;      /* Cor primária */
	--bg-primary: #ffffff;         /* Fundo principal */
	--text-primary: #1a1a1a;       /* Texto principal */
	/* ... mais variáveis ... */
}

/* Para Modo Escuro */
html[data-theme="dark"] {
	--primary-color: #ff8533;      /* Cor primária (mais clara) */
	--bg-primary: #0d0d0d;         /* Fundo principal (muito escuro) */
	--text-primary: #f5f5f5;       /* Texto principal (muito claro) */
	/* ... mais variáveis ... */
}
```

### Adicionar Nova Variável

1. Defina em `:root` (modo claro)
2. Redefina em `html[data-theme="dark"]` (modo escuro)
3. Use no CSS: `color: var(--sua-variavel)`

Exemplo:
```css
:root {
	--custom-bg: #f0f0f0;
}

html[data-theme="dark"] {
	--custom-bg: #2a2a2a;
}

.meu-elemento {
	background: var(--custom-bg);
}
```

### Personalizar Botão de Tema

Modifique os estilos em `theme.css`:

```css
.theme-toggler {
	background-color: transparent;
	border: 2px solid var(--navbar-text);
	/* ... customize aqui ... */
}
```

---

## Troubleshooting

### Problema: Flash de Cor ao Carregar

**Causa**: Script de tema inline não está carregando antes do CSS
**Solução**: Verifique se o script inline está no `<head>` antes do CSS

### Problema: Tema não Persiste

**Causa 1**: localStorage desabilitado no navegador
**Solução**: Abilitar localStorage ou usar cookie como fallback

**Causa 2**: Chave de localStorage incorreta
**Solução**: Verifique se a chave é `epi-safest ore-theme`

```javascript
// No console:
localStorage.getItem('epi-safest ore-theme')
```

### Problema: Cores não Mudam

**Causa**: CSS não está usando variáveis
**Solução**: Certifique-se de usar `var(--nome-variavel)` no CSS

```css
/* ❌ Errado */
.elemento { color: #1a1a1a; }

/* ✅ Correto */
.elemento { color: var(--text-primary); }
```

### Problema: Botão Não Aparece

**Causa**: ID do botão está incorreto
**Solução**: Verifique se o botão tem `id="themeToggler"`

```html
<!-- Deve ter este ID -->
<button id="themeToggler" class="theme-toggler">
	<i class="bi bi-moon-stars-fill"></i>
</button>
```

### Problema: Preferência do Sistema não Funciona

**Causa**: Media query não é suportada no navegador
**Solução**: Navegadores modernos suportam - use Chrome/Firefox/Edge recentes

```javascript
// Verificar suporte
if (window.matchMedia) {
	console.log('Suportado');
} else {
	console.log('Não suportado');
}
```

---

## Variáveis CSS Disponíveis

```css
/* Cores Primárias */
--primary-color
--primary-dark
--primary-light
--primary-lighter

/* Cores Neutras */
--bg-primary         /* Fundo principal (corpo) */
--bg-secondary       /* Fundo secundário (páginas) */
--bg-tertiary        /* Fundo terciário (headers) */

/* Texto */
--text-primary       /* Texto principal */
--text-secondary     /* Texto secundário */
--text-tertiary      /* Texto terciário */
--text-light         /* Texto claro (sempre branco) */

/* Navbar */
--navbar-bg
--navbar-text
--navbar-hover

/* Cards */
--card-bg
--card-shadow
--card-shadow-hover

/* Footer */
--footer-bg
--footer-text
--footer-border

/* Input/Form */
--input-bg
--input-border
--input-text
--input-placeholder

/* Botões */
--button-bg
--button-text
--button-hover-bg

/* Listas */
--list-item-bg
--list-item-text
--list-item-hover-bg
--list-item-hover-text
--list-item-active-bg
--list-item-active-text

/* Bordas */
--border-color
--border-light

/* Efeitos */
--transition-speed       /* Velocidade das transições (0.3s) */
--transition-timing      /* Função de timing (ease-in-out) */

/* Accessibility */
--focus-color
--focus-shadow
```

---

## Compatibilidade

### Navegadores Suportados

| Navegador | Versão | Status |
|-----------|--------|--------|
| Chrome | 76+ | ✅ Suportado |
| Firefox | 67+ | ✅ Suportado |
| Safari | 12.1+ | ✅ Suportado |
| Edge | 79+ | ✅ Suportado |
| Opera | 63+ | ✅ Suportado |
| IE 11 | - | ❌ Não Suportado |

### Recursos Usados

- CSS Custom Properties (Variáveis CSS)
- Media Queries (prefers-color-scheme)
- localStorage API
- ES6 Classes
- CustomEvent

---

## Performance

### Otimizações Implementadas

- ✅ Script inline de aplicação rápida no head (zero flash)
- ✅ Classe `.no-transition` para desabilitar transições no carregamento
- ✅ Transições suaves (0.3s)
- ✅ Suporte a `prefers-reduced-motion`
- ✅ Sem JavaScript até o clique (CSS variáveis fazem o trabalho)

### Métricas

- Script: ~2KB (comprimido)
- CSS: ~8KB (comprimido)
- Performance: Sem impacto visível (transições 0.3s)

---

## Exemplos Avançados

### 1. Tema com Preferência de Hora

```javascript
// Escuro após 18h, claro antes de 18h
function setThemeByTime() {
	const hour = new Date().getHours();
	const theme = hour >= 18 ? 'dark' : 'light';
	window.themeSwitcher.setTheme(theme);
}

// Chamar ao iniciar
setThemeByTime();

// Verificar a cada hora
setInterval(setThemeByTime, 3600000);
```

### 2. Sincronizar Entre Abas

```javascript
// Detectar mudanças de tema em outra aba
window.addEventListener('storage', (event) => {
	if (event.key === 'epi-safest ore-theme') {
		// Recarregar tema
		window.location.reload();
	}
});
```

### 3. Tema com Animação Customizada

```javascript
// Animar a transição de tema
document.addEventListener('themechange', () => {
	document.documentElement.classList.add('theme-transitioning');
	setTimeout(() => {
		document.documentElement.classList.remove('theme-transitioning');
	}, 300);
});
```

---

## Suporte e Contribuições

Para reportar bugs ou sugerir melhorias, verifique o arquivo `THEME_TEST_CHECKLIST.html` para testes detalhados.

---

**Versão**: 1.0  
**Última Atualização**: 2024  
**Status**: Pronto para Produção ✅
