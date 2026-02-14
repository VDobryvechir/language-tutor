import { useState, useEffect } from 'react';
import AddIcon from '@mui/icons-material/Add';
import Avatar from '@mui/material/Avatar';
import Dialog from '@mui/material/Dialog';
import DialogTitle from '@mui/material/DialogTitle';
import List from '@mui/material/List';
import ListItem from '@mui/material/ListItem';
import ListItemAvatar from '@mui/material/ListItemAvatar';
import ListItemButton from '@mui/material/ListItemButton';
import ListItemText from '@mui/material/ListItemText';
import PersonIcon from '@mui/icons-material/Person';
import TextField from '@mui/material/TextField';
import { blue } from '@mui/material/colors';
import { getDbKeyList, dbPayloadResponse } from '../../../providers/IndexedStorage';
import translate from '../../../i18n/translate';
import "./ClueLineDialog.css";
export interface LineBlock {
    key: string;
    value: string;
}
export interface Props {
    open: boolean;
    index: number;
    onClose: (operation: string, line: number) => void;
    items?: LineBlock[];
}
export const LineOperations: LineBlock[] = [
  {
      key: "Clue",
      value: "Clue this line to the line below"
  },
  {
      key: "RemoveSoft",
      value: "Remove this line in texts and reduce all time ends after"                        
  },
  {
      key: "RemoveHard",
      value: "Remove this line in texts and audio"
  } 
];
const ClueLineDialog = ({ onClose, open, index, items }: Props) => {
    if (!open) {
        return <></>;
    }
    if (!items) {
        items = LineOperations;
    }
    const handleClose = () => {
        onClose("", index);
    };

    const handleListItemClick = (value: string) => {
        onClose(value, index);
    };


    return (
        <Dialog onClose={handleClose} open={open}>
            <DialogTitle>{translate("Operations with line {0}", (index+1)+"")}</DialogTitle>
            <div className="clue-link-dialog__content">
                <div onClick={() => handleListItemClick("")}>
                   {translate("Choose an operation with the line")}
                </div> 
                <List sx={{ pt: 0 }}>
                    {items.map((item) => (
                        <ListItem disableGutters key={item.key}>
                            <ListItemButton onClick={() => handleListItemClick(item.key)}>
                                <ListItemAvatar>
                                    <Avatar sx={{ bgcolor: blue[100], color: blue[600] }}>
                                        <PersonIcon />
                                    </Avatar>
                                </ListItemAvatar>
                                <ListItemText primary={item.value} />
                            </ListItemButton>
                        </ListItem>
                    ))}
                </List>
            </div>
        </Dialog>
    );
}

export default ClueLineDialog;
