/**
 * Theme Switcher Controller
 * Gerencia a alternância entre temas Light/Dark com persistência
 * e suporte a preferência do sistema
 */

class ThemeSwitcher {
    constructor() {
        // Constantes
        this.STORAGE_KEY = 'epi-safest ore-theme';
        this.THEME_LIGHT = 'light';
        this.THEME_DARK = 'dark';
        this.THEME_ATTRIBUTE = 'data-theme';
        this.NO_TRANSITION_CLASS = 'no-transition';

        // Cache DOM
        this.html = document.documentElement;
        this.button = null;

        // Inicializar
        this.init();
    }

    /**
     * Inicializa o controlador de tema
     */
    init() {
        this.applyTheme();
        this.setupButton();
        this.setupListeners();
        this.removeNoTransitionClass();
    }

    /**
     * Aplica o tema apropriado ao carregar a página
     * Prioridade: 1) localStorage 2) preferência do sistema 3) light (padrão)
     */
    applyTheme() {
        // Adicionar classe para desabilitar transições durante o carregamento
        this.html.classList.add(this.NO_TRANSITION_CLASS);

        const savedTheme = this.getSavedTheme();
        const systemTheme = this.getSystemTheme();
        const themeToApply = savedTheme || systemTheme || this.THEME_LIGHT;

        this.setTheme(themeToApply, false);
    }

    /**
     * Obtém o tema salvo no localStorage
     * @returns {string|null} Tema salvo ou null
     */
    getSavedTheme() {
        try {
            return localStorage.getItem(this.STORAGE_KEY);
        } catch (e) {
            console.warn('localStorage não disponível:', e);
            return null;
        }
    }

    /**
     * Obtém a preferência de tema do sistema
     * @returns {string} 'dark', 'light' ou null
     */
    getSystemTheme() {
        if (window.matchMedia && window.matchMedia('(prefers-color-scheme: dark)').matches) {
            return this.THEME_DARK;
        }
        return null;
    }

    /**
     * Define o tema atual
     * @param {string} theme - 'light' ou 'dark'
     * @param {boolean} save - Se deve salvar no localStorage (padrão: true)
     */
    setTheme(theme, save = true) {
        if (![this.THEME_LIGHT, this.THEME_DARK].includes(theme)) {
            console.warn(`Tema inválido: ${theme}`);
            return;
        }

        // Aplicar tema ao HTML
        this.html.setAttribute(this.THEME_ATTRIBUTE, theme);

        // Atualizar cor da meta tag theme-color para mobile
        this.updateMetaThemeColor(theme);

        // Salvar no localStorage
        if (save) {
            this.saveTheme(theme);
        }

        // Disparar evento customizado
        this.dispatchThemeChangeEvent(theme);

        // Atualizar UI do botão
        this.updateButtonUI(theme);
    }

    /**
     * Salva o tema no localStorage
     * @param {string} theme - Tema a ser salvo
     */
    saveTheme(theme) {
        try {
            localStorage.setItem(this.STORAGE_KEY, theme);
        } catch (e) {
            console.warn('Erro ao salvar tema no localStorage:', e);
        }
    }

    /**
     * Limpa a preferência de tema do localStorage (retorna ao padrão do sistema)
     */
    clearSavedTheme() {
        try {
            localStorage.removeItem(this.STORAGE_KEY);
        } catch (e) {
            console.warn('Erro ao limpar tema do localStorage:', e);
        }
    }

    /**
     * Alterna entre tema claro e escuro
     */
    toggleTheme() {
        const currentTheme = this.html.getAttribute(this.THEME_ATTRIBUTE) || this.THEME_LIGHT;
        const newTheme = currentTheme === this.THEME_LIGHT ? this.THEME_DARK : this.THEME_LIGHT;
        this.setTheme(newTheme);
    }

    /**
     * Configura o botão de alternância
     */
    setupButton() {
        this.button = document.getElementById('themeToggler');
        if (!this.button) {
            console.warn('Botão de tema não encontrado');
            return;
        }

        // Adicionar event listener ao botão
        this.button.addEventListener('click', (e) => {
            e.preventDefault();
            this.toggleTheme();
        });

        // Atualizar UI inicial do botão
        const currentTheme = this.html.getAttribute(this.THEME_ATTRIBUTE) || this.THEME_LIGHT;
        this.updateButtonUI(currentTheme);
    }

    /**
     * Atualiza a UI do botão com o ícone apropriado
     * @param {string} theme - Tema atual
     */
    updateButtonUI(theme) {
        if (!this.button) return;

        const icon = this.button.querySelector('i');
        const label = this.button.querySelector('.theme-label');

        if (theme === this.THEME_DARK) {
            icon?.setAttribute('class', 'bi bi-brightness-high-fill');
            if (label) label.textContent = 'Claro';
        } else {
            icon?.setAttribute('class', 'bi bi-moon-stars-fill');
            if (label) label.textContent = 'Escuro';
        }
    }

    /**
     * Atualiza a meta tag theme-color para mobile
     * @param {string} theme - Tema atual
     */
    updateMetaThemeColor(theme) {
        let themeColor = '#ff6600';
        if (theme === this.THEME_DARK) {
            themeColor = '#0d0d0d';
        }

        let metaThemeColor = document.querySelector('meta[name="theme-color"]');
        if (!metaThemeColor) {
            metaThemeColor = document.createElement('meta');
            metaThemeColor.setAttribute('name', 'theme-color');
            document.head.appendChild(metaThemeColor);
        }
        metaThemeColor.setAttribute('content', themeColor);
    }

    /**
     * Dispara evento customizado quando tema muda
     * @param {string} theme - Novo tema
     */
    dispatchThemeChangeEvent(theme) {
        const event = new CustomEvent('themechange', {
            detail: { theme: theme },
            bubbles: true,
            cancelable: false
        });
        document.dispatchEvent(event);
    }

    /**
     * Remove a classe que desabilita transições
     */
    removeNoTransitionClass() {
        // Aguardar um tick para aplicar a transição
        setTimeout(() => {
            this.html.classList.remove(this.NO_TRANSITION_CLASS);
        }, 0);
    }

    /**
     * Monitora mudanças na preferência do sistema
     */
    setupListeners() {
        if (!window.matchMedia) return;

        const darkModeMediaQuery = window.matchMedia('(prefers-color-scheme: dark)');

        // Suporte para navegadores antigos
        if (darkModeMediaQuery.addListener) {
            darkModeMediaQuery.addListener((e) => this.handleSystemThemeChange(e));
        } else {
            darkModeMediaQuery.addEventListener('change', (e) => this.handleSystemThemeChange(e));
        }
    }

    /**
     * Trata mudanças na preferência de tema do sistema
     * @param {MediaQueryListEvent} e - Evento de mudança de media query
     */
    handleSystemThemeChange(e) {
        // Só reaplicar tema do sistema se o usuário não tiver preferência salva
        if (!this.getSavedTheme()) {
            const newTheme = e.matches ? this.THEME_DARK : this.THEME_LIGHT;
            this.setTheme(newTheme, false);
        }
    }

    /**
     * Retorna o tema atual
     * @returns {string} Tema atual ('light' ou 'dark')
     */
    getCurrentTheme() {
        return this.html.getAttribute(this.THEME_ATTRIBUTE) || this.THEME_LIGHT;
    }

    /**
     * Retorna se o tema escuro está ativo
     * @returns {boolean} true se tema escuro está ativo
     */
    isDarkMode() {
        return this.getCurrentTheme() === this.THEME_DARK;
    }

    /**
     * Retorna se o tema claro está ativo
     * @returns {boolean} true se tema claro está ativo
     */
    isLightMode() {
        return this.getCurrentTheme() === this.THEME_LIGHT;
    }
}

/**
 * Inicializa o Theme Switcher quando o DOM estiver pronto
 */
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => {
        window.themeSwitcher = new ThemeSwitcher();
        setupMobileThemeToggler();
    });
} else {
    // DOM já foi carregado
    window.themeSwitcher = new ThemeSwitcher();
    setupMobileThemeToggler();
}

/**
 * Configura o botão de tema mobile
 */
function setupMobileThemeToggler() {
    const buttonMobile = document.getElementById('themeTogglerMobile');
    if (!buttonMobile) return;

    buttonMobile.addEventListener('click', (e) => {
        e.preventDefault();
        if (window.themeSwitcher) {
            window.themeSwitcher.toggleTheme();
            updateMobileThemeButtonUI(window.themeSwitcher.getCurrentTheme());
        }
    });

    // Atualizar UI inicial do botão
    if (window.themeSwitcher) {
        updateMobileThemeButtonUI(window.themeSwitcher.getCurrentTheme());
    }
}

/**
 * Atualiza a UI do botão de tema mobile
 * @param {string} theme - Tema atual
 */
function updateMobileThemeButtonUI(theme) {
    const buttonMobile = document.getElementById('themeTogglerMobile');
    if (!buttonMobile) return;

    const icon = buttonMobile.querySelector('i');
    const label = buttonMobile.querySelector('.theme-label-mobile');

    if (theme === 'dark') {
        icon?.setAttribute('class', 'bi bi-brightness-high-fill');
        if (label) label.textContent = 'Modo Claro';
    } else {
        icon?.setAttribute('class', 'bi bi-moon-stars-fill');
        if (label) label.textContent = 'Modo Escuro';
    }
}

// Ouvir mudanças de tema e atualizar botão mobile
document.addEventListener('themechange', (e) => {
    updateMobileThemeButtonUI(e.detail.theme);
});

/**
 * API pública global para acesso ao Theme Switcher
 * Exemplo de uso:
 * 
 * // Alternar tema
 * window.themeSwitcher.toggleTheme();
 * 
 * // Definir tema específico
 * window.themeSwitcher.setTheme('dark');
 * 
 * // Obter tema atual
 * const currentTheme = window.themeSwitcher.getCurrentTheme();
 * 
 * // Verificar modo escuro
 * if (window.themeSwitcher.isDarkMode()) {
 *     console.log('Modo escuro ativo');
 * }
 * 
 * // Ouvir mudanças de tema
 * document.addEventListener('themechange', (e) => {
 *     console.log('Tema alterado para:', e.detail.theme);
 * });
 * 
 * // Resetar para preferência do sistema
 * window.themeSwitcher.clearSavedTheme();
 */
