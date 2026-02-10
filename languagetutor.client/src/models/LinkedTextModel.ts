export type LinkedTextBlockStyle = '' | 'button' | 'pair';
export type LinkedTextRowStyle = '';
export type LinkedTextStyle = '';
export type HidInfo = Record<string, boolean>;

export interface LinkedTextBlock {
    ext?: string;
    title?: string;
    txt: string;
    stil?: LinkedTextBlockStyle[];
    hid?: HidInfo;
    kids?: LinkedTextBlock[];
}

export interface LinkedTextRowProps {
    blocks: LinkedTextBlock[];
    stil?: LinkedTextRowStyle[];
    hid?: HidInfo;
}
 
export interface LinkedTextProps {
    rows: LinkedTextRowProps[];
    stil?: LinkedTextStyle[];
    hid?: HidInfo;
}
