const { contextBridge, ipcRenderer } = require('electron');

contextBridge.exposeInMainWorld('posDesktopBridge', Object.freeze({
  listPrinters: () => ipcRenderer.invoke('pos:list-printers'),
  printReceipt: (payload) => ipcRenderer.invoke('pos:print-receipt', payload),
}));
