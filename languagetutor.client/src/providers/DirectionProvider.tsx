import { ReactNode, useEffect, useMemo } from 'react';
import createCache from '@emotion/cache';
import { CacheProvider } from '@emotion/react';
import { prefixer } from 'stylis';
import rtlPlugin from 'stylis-plugin-rtl';
import { createTheme, ThemeProvider } from '@mui/material/styles';
import { getLanguageDirection } from '../i18n/locales';

const ltrCache = createCache({ key: 'mui' });
const rtlCache = createCache({ key: 'muirtl', stylisPlugins: [prefixer, rtlPlugin] });

interface Props {
    locale: string;
    children: ReactNode;
}

// Switches the whole page (document, MUI theme and emotion styles) between LTR and RTL
// depending on the UI locale.
const DirectionProvider = ({ locale, children }: Props) => {
    const direction = getLanguageDirection(locale);

    useEffect(() => {
        document.documentElement.dir = direction;
        document.documentElement.lang = locale;
    }, [direction, locale]);

    const theme = useMemo(() => createTheme({ direction }), [direction]);

    return (
        <CacheProvider value={direction === 'rtl' ? rtlCache : ltrCache}>
            <ThemeProvider theme={theme}>{children}</ThemeProvider>
        </CacheProvider>
    );
};

export default DirectionProvider;
