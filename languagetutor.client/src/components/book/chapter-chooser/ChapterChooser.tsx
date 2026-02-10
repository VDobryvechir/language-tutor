import { useParams } from 'react-router-dom';
import translate from '../../../i18n/translate';
import './ChapterChooser.css';
import { Link } from 'react-router-dom';
import { Book } from '../../../models/Book.ts';
import ChapterEpub from './ChapterEpub.tsx';

import { getBookForResource } from '../../../providers/TestMode.ts';

interface Props {
    code: string;
};
const ChapterChooser = ({  }: Props) => {
    let { resource, book } = useParams();
    if (!resource || !book) {
        return <></>;
    }
    const bok: Book | null = getBookForResource(resource, book);
    const n = bok?.chapters || 0;
    const data = [];
    for (let i = 1; i <= n; i++) {
        data.push(
            {
                code: "" + i,
                name: ""+i,
            }
        )
    }
    return (
        <div className="chapter-chooser">
            <div className="chapter-chooser__title">{translate(n===0? "Book not found": "Choose chapter")}</div>
            <div className="chapter-chooser__pool">
                {data.map((b) => (
                    <Link to={b.code} key={b.code }>
                        <div className="chapter-chooser__item">
                            <span>{b.name}</span>
                        </div>
                    </Link>
                ))}
                <div className="chapter-chooser__item _epub">
                    <ChapterEpub amount={n} resource={resource} book={ book} />
                </div>
            </div>
       </div>
    )

}

export default ChapterChooser;
