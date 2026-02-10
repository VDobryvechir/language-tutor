import { apiRequest } from "./ApiContext";
import { ComprehensiveResponse } from "../models/ComprehensiveResponse";
import { LinesAndLang } from "../models/LinesAndLang";
import { RepetitionModel } from "../models/RepetitionModel";
import { combineForeignAll } from "./RepititionContext";

interface TranslationBlock {
    [key: string]: Promise<ComprehensiveResponse> | ComprehensiveResponse; 
}
interface TranslationCache {
    [key: string]: TranslationBlock;
}
const translationUrl = "/api/word";
const translationCache: TranslationCache = {};

export const executeTranslations = (srcLang: string, dstLang: string[], text: string[], foreign?: LinesAndLang[]): Promise<ComprehensiveResponse> => {
    const body = {
        originalLanguage: srcLang,
        text: text,
        languages: dstLang,
        foreign: foreign,
    };
    return apiRequest(translationUrl, "POST", JSON.stringify(body));  
};

export const executeTranslationEpub = (srcLang: string, dstLang: string[], text: string[], foreign?: LinesAndLang[], resource?:string): Promise<any> => {
    let api = resource || window.location.pathname.substring('/tutor/'.length);
    const body = {
        originalLanguage: srcLang,
        text: text,
        languages: dstLang,
        foreign: foreign,
        resource: api,
    };
    return apiRequest("/api/epub", "POST", JSON.stringify(body));
};

export const executeChapterEpub = (repetitionModel: RepetitionModel, resource?: string) => {
    const foreign: LinesAndLang[] = combineForeignAll(repetitionModel);
    const srcLang: string = repetitionModel.sourceLanguage;
    const dstLang: string[] = Object.keys(repetitionModel.activeLanguages);
    const text: string[] = repetitionModel.sourceLines;
    return executeTranslationEpub(srcLang, dstLang, text, foreign, resource);
};
export const executeCachedTranslation = (srcLang: string, dstLang: string[], text: string, foreign?: LinesAndLang[]): Promise<ComprehensiveResponse> => {
   const key = srcLang + dstLang.join("_");
   let translationBlock = translationCache[key];
   if (!translationBlock) {
       translationBlock = {};
       translationCache[key] = translationBlock;
   }
   if (translationBlock[text]) {
       if (translationBlock[text] instanceof Promise) {
           return translationBlock[text] as Promise<ComprehensiveResponse>;   
       }
       return Promise.resolve(translationBlock[text]);
    }
   translationBlock[text] = executeTranslations(srcLang, dstLang, [text], foreign).then((data)=> translationBlock[text]=data);
   return translationBlock[text] as Promise<ComprehensiveResponse>;
};

export const executeTranslationsForSingleLanguage = (srcLang: string, dstLang: string, text: string[]): Promise<string[]> => {
    return executeTranslations(srcLang, [dstLang], text).then((res: ComprehensiveResponse) => res?.lines && res.lines[0].text || [""]);
}
