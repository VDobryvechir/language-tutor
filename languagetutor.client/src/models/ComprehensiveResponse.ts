import { TranslationResponse, AdvancedTranslationResponse } from './TranslationResponse';
import { WordDictionary } from './WordDictionary';

export interface ComprehensiveResponse {
    lines: TranslationResponse[]; // lines are deprecated and will be removed, they must be replaced with advancedLines
    advancedLines: AdvancedTranslationResponse[];
    words: WordDictionary;
}
