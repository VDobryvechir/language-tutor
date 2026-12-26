export const LOCALES = {
    ENGLISH: 'en',
    BOKMAL: 'nb',
    NYNORSK: 'nn',
    GERMAN: 'de',
    UKRAINIAN: 'uk',
    POLISH: 'pl',
    RUSSIAN: 'ru',
    ITALIAN: 'it',
    BULGARIAN: 'bg',
    CZECH: 'cs',
    SWEDISH: 'sv',
    DANISH: 'da',
    FRENCH: 'fr',
    SPANISH: 'es',
    GREEK: 'el',
    PORTUGUESE: 'pt',
    HEBREW: 'he',
    ROMANIAN: 'ro',
    LATVIAN: 'lv',
    LITHUANIAN: 'lt',
    HUNGARIAN: 'hu',
    ESTONIAN: 'et',
    FINNISH: 'fi',
    DUTCH: 'nl',
    TURKISH: 'tr',
    ARABIC: 'ar',
};
export const ALL_LOCALES = ['en','nb','nn','de','uk','pl','fr','es','it','el','ru','bg','cs','sv','da','pt','he','ro','lv','lt','hu','et','fi','nl','tr','ar'];

export const DEFAULT_LOCALE = LOCALES.BOKMAL;

export type TextDirection = 'ltr' | 'rtl';

export const RTL_LOCALES = [LOCALES.HEBREW, LOCALES.ARABIC];

export const getLanguageDirection = (lang?: string): TextDirection => lang && RTL_LOCALES.includes(lang) ? 'rtl' : 'ltr';
