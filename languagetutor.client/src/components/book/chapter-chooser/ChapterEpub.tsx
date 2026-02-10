import { useEffect, useState } from 'react';
import { loadPartialRepetitionModel } from '../../../providers/BookDataLoad.ts';
import { RepetitionModel } from '../../../models/RepetitionModel.ts';
import { executeChapterEpub } from '../../../providers/TranslationApi';
import { showError, showInfo } from '../../../providers/Notifier';
import { getInitialRepetitionModel } from '../../../providers/RepititionContext.ts';

interface Props {
    amount: number;
    resource: string;
    book: string;
};
const ChapterEpub = ({ amount, resource, book }: Props) => {
    const [stage, setStage] = useState(-1);
    const [repetitionModel, setRepetitionModel] = useState<Partial<RepetitionModel>>({});

    useEffect(() => {
        if (stage < 0) {
            return;
        }
        if (stage === amount * 2) {
            setStage(-1);
            showInfo("Completed");
            return;
        }
        const chapter = (stage >> 1) + 1;
        const chapterStr = chapter + '';

        if ((stage & 1) == 0) {
            loadPartialRepetitionModel(resource, book, chapterStr).then((model: Partial<RepetitionModel>) => {
                model = getInitialRepetitionModel(model);
                setRepetitionModel(model);
                console.log('model',model);
                setStage(stage + 1);
            });
        } else {
            executeChapterEpub(repetitionModel as RepetitionModel, resource + '/' + book + '/' + chapterStr).then((data: any) => {
                if (data?.advancedLines) {
                    setStage(stage + 1);
                } else {
                    showError("Problem");
                }
                console.log(data);
            });
        }
       },[stage]

    );

    const startLoading = () => {
        setStage(0);
    };
    if (stage >= 0) {
        const progress = Math.round((stage / (amount*2)) * 100);
        return (
           <div className="chapterEpub-container">
              <div className="chapterEpub-circle" style={{  
                     background: "conic-gradient(yellow " + progress + "%, #222 0)",
                  }}>
                  <span>{progress}%</span>
              </div>       
           </div>
        );
    }
    return (
        <div onClick={startLoading} style={{cursor: "pointer"} }>
        EPUB
        </div>
    );
}

export default ChapterEpub;
