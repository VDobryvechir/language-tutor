import { LinkedTextProps } from './LinkedTextModel';
export interface TranslationResponse {
    text: string[];
    language: string;
};

export interface AdvancedTranslationResponse {
    language: string;
    text?: LinkedTextProps;
};