import { useEffect, useState } from 'react';
import Button from '@mui/material/Button';
import Dialog from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import DialogContent from '@mui/material/DialogContent';
import DialogActions from '@mui/material/DialogActions';
import TextField from '@mui/material/TextField';
import { createTheme, Direction, Theme, ThemeProvider } from '@mui/material/styles';
import DownloadIcon from '@mui/icons-material/Download';
import DescriptionIcon from '@mui/icons-material/Description';
import DataObjectIcon from '@mui/icons-material/DataObject';
import translate from '../../../i18n/translate';
import { downloadMedia, downloadJson } from '../../../providers/DownloadUtils';
import "./DownloadDialog.css";
export interface Props {
    open: boolean;
    operation: string;
    url: string;
    method: string;
    fileName: string;
    payload: unknown;
    jsonPayload?: (name: string) => unknown;
    onClose: (value: string) => void;
}

const darkThemes: Partial<Record<Direction, Theme>> = {};

// Keeps the page's text direction (RTL for Hebrew and Arabic) inside the dark dialog theme.
const getDarkTheme = (outer: Theme): Theme => {
    const direction = outer?.direction || 'ltr';
    return darkThemes[direction] ??= createTheme({
        direction,
        palette: {
            mode: 'dark',
            primary: { main: '#7aa2ff' },
            background: { paper: '#1e2230', default: '#151821' },
        },
        shape: { borderRadius: 10 },
    });
};

const DownloadDialog = ({ onClose, operation, open, url, method, payload, jsonPayload, fileName }: Props) => {
    const [name, setName] = useState(fileName);
    const [busy, setBusy] = useState(false);

    // Start with a fresh file name every time the dialog is opened.
    useEffect(() => {
        if (open) {
            setName(fileName);
            setBusy(false);
        }
    }, [open, fileName]);

    if (!open) {
        return <></>;
    }
    const trimmedName = name.trim();

    const handleClose = () => {
        onClose("");
    };

    const handleOdtClick = () => {
        setBusy(true);
        downloadMedia(url, method, payload, trimmedName + ".odt").then(() => {
            onClose("");
        }).catch(() => {
            onClose("Error");
        }).finally(() => setBusy(false));
    };

    const handleJsonClick = () => {
        try {
            downloadJson(jsonPayload!(trimmedName), trimmedName + ".json");
            onClose("");
        } catch {
            onClose("Error");
        }
    };

    const disabled = busy || !trimmedName;

    return (
        <ThemeProvider theme={getDarkTheme}>
            <Dialog onClose={handleClose} open={open} fullWidth maxWidth="xs"
                PaperProps={{ className: "download-dialog__paper" }}>
                <DialogTitle className="download-dialog__title">
                    <DownloadIcon className="download-dialog__title-icon" />
                    {translate(operation || "Download")}
                </DialogTitle>
                <DialogContent>
                    <TextField
                        label="Name"
                        variant="outlined"
                        size="small"
                        fullWidth
                        margin="dense"
                        autoFocus
                        value={name}
                        onChange={(event) => setName(event.target.value)}
                    />
                    <div className="download-dialog__formats">
                        <Button
                            className="download-dialog__format"
                            variant="outlined"
                            disabled={disabled}
                            onClick={handleOdtClick}
                        >
                            <DescriptionIcon className="download-dialog__format-icon" />
                            <span className="download-dialog__format-label">ODT</span>
                            <span className="download-dialog__format-ext">{trimmedName || "…"}.odt</span>
                        </Button>
                        {jsonPayload ?
                            <Button
                                className="download-dialog__format"
                                variant="outlined"
                                disabled={disabled}
                                onClick={handleJsonClick}
                            >
                                <DataObjectIcon className="download-dialog__format-icon" />
                                <span className="download-dialog__format-label">JSON</span>
                                <span className="download-dialog__format-ext">{trimmedName || "…"}.json</span>
                            </Button> : null
                        }
                    </div>
                </DialogContent>
                <DialogActions>
                    <Button color="inherit" onClick={handleClose}>{translate("Cancel")}</Button>
                </DialogActions>
            </Dialog>
        </ThemeProvider>
    );
}

export default DownloadDialog;
