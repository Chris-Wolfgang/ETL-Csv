type: fix

`ReadCheckpointAsync` and `ResumeFromCheckpointAsync` accept a checkpoint file that starts with a UTF-8 byte order mark, as Notepad and PowerShell 5 write it, instead of throwing `FormatException` (#1014).
