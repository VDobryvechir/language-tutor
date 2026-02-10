import { useState, useEffect } from 'react';
import "./InlineTranslation.css";
import { executeCachedTranslation } from '../../../providers/TranslationApi';
import { AdvancedTranslationResponse } from '../../../models/TranslationResponse';
import { LinkedTextProps } from '../../../models/LinkedTextModel';
import { getFilteredStringList } from '../../../providers/StorageUtils';
import { ComprehensiveResponse } from '../../../models/ComprehensiveResponse';
import DictionaryDialog from '../../common/dictionary-dialog/DictionaryDialog';
import { WordDictionary } from '../../../models/WordDictionary';
import { LinkedText } from '../../common/linked-text/LinkedText';
import { LinesAndLang } from '../../../models/LinesAndLang';

export interface Props {
    text: string;
    lang: string; 
    srcLang: string;
    dstLang: string[];
    langFilter?: { [key: string]: boolean; }
    mode?: number;
    prefix?: string;
    foreign?: LinesAndLang[];
};


const InlineTranslation = ({ text, lang, srcLang, dstLang, langFilter, mode, prefix, foreign }: Props) => {
    const [htmlBlock, setHtmlBlock] = useState<LinkedTextProps | null>(null);
    const [dictionary, setDictionary] = useState({} as WordDictionary);
    const [word, setWord] = useState("");
    useEffect(() => {
        let mounted = true;
        let dst = getFilteredStringList(dstLang, langFilter);
        if (langFilter && langFilter[srcLang]) {
            let srcItem = dst.find(it => it === srcLang);
            if (!srcItem) {
                dst = [srcLang].concat(dst);
            }
        }
        executeCachedTranslation(srcLang, dst, text, foreign )
            .then((data: ComprehensiveResponse) => {
                if (mounted) {
                    const item: AdvancedTranslationResponse | undefined = (data?.advancedLines || []).find((it: AdvancedTranslationResponse) => it.language === lang);
                    setHtmlBlock(item?.text || null);
                }
                if (data?.words) {
                    setDictionary(data.words);
                }
            })
        return () => { mounted = false; }
    }, [text, lang, srcLang]);

    const hid = mode === 1 ? { "pairTotal": true } : undefined;
    const showDialog = (ev: any) => {
        const ord = (ev?.target ? ev.target.innerText : "").trim();
        if (ord && dictionary) {
            setWord(ord);
        }
    };
    return (
        <div>
            <div>
                {prefix ? <span>{prefix} </span> : null}
                <span style={{ cursor: "pointer" }} onClick={showDialog} >
                    {htmlBlock && <LinkedText {...htmlBlock} hid={hid} />}
                </span>
            </div>
            <DictionaryDialog lang={srcLang} open={!!word} word={word} entry={word && dictionary && dictionary[word.toLowerCase()] || {}} langFilter={langFilter} onClose={() => setWord("")}></DictionaryDialog>
        </div>
    );
}

export default InlineTranslation;
