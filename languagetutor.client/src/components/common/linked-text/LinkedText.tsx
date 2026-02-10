import { LinkedTextBlock, LinkedTextRowProps, LinkedTextProps } from '../../../models/LinkedTextModel.ts';
import { resolveExtByATag } from '../../../GeneralConfig.ts';

function camelToKebab(s: string): string {
    return s
        .replace(/([a-z0-9])([A-Z])/g, '$1-$2') // insert hyphen before capitals
        .replace(/([A-Z])([A-Z][a-z])/g, '$1-$2') // handle consecutive capitals
        .toLowerCase();
}
function processStil(stil: string): string {
    if (!stil) {
        return '';
    }
    if (!stil.startsWith('pair')) {
        return stil;
    }
    return camelToKebab(stil);
}
export function StyledTextElement({ext, stil,txt,hid, kids}: LinkedTextBlock) {
    const inner = (
        <>
            {txt}
            {kids && kids.map((kid: LinkedTextBlock, index: number) => <LinkedStyledTextElement {...kid} key={index} />)}
        </>
    );
    if (!stil?.length) {
        if (ext) {
            return <a target="_blank" href={ext}>
                {inner }
            </a>
        } 
        return (
            <span>
                {inner}
            </span>
        );
    }
    if (hid && stil.find((stl:string)=>hid[stl])) {
        return (
           <></> 
        );  
    }  
    const styles = stil.map(processStil).join(' ');
    const res = (
        <span className={styles}>
            {inner}
        </span>
    );
    if (ext) {
        return <a target="_blank" href={ext} className={styles }>
            { res }
        </a>
    }
    return res; 
}

export function LinkedStyledTextElement({ext, ...rest}: LinkedTextBlock) {
    const outsideExt = resolveExtByATag ? '' : ext;
    if (!outsideExt) {
        return <StyledTextElement {...rest} ext={ ext } />;
    }
    const handlePress= async ()=> {
        window.location.href = outsideExt!;
    }
    return (
        <span onClick={handlePress} >
             <StyledTextElement {...rest} />
        </span>
    ); 
}


export function LinkedTextRow({ blocks, stil, hid }: LinkedTextRowProps) {
    const items = blocks.map((block, index: number) => (<LinkedStyledTextElement key={index} {...block} hid={hid } />));
    if (!stil) {
       return (
           <div>
             {items}
           </div> 
       );
    }	
    if (hid && stil.find((stl:string) => hid[stl])) {
        return (
           <></> 
        );  
    }  
    const styles = stil.map(processStil).join(' ');
    return (
        <div className={styles}>
            {items}
        </div>
    );
}
 
export function LinkedText({ rows, stil, hid }: LinkedTextProps) {
    const items = rows.map((row, index) => (<LinkedTextRow key={index} {...row} hid={hid } />));
    if (!stil) {
       return (
           <>
             {items}
           </> 
       );
    }
    if (hid && stil.find((stl)=>hid[stl])) {
        return (
           <></> 
        );  
    }  
    const styles = stil.map(processStil).join(' ');	
    return (
        <div className={styles}>
            {items}
        </div>
    );
}

