const path = require('node:path');
const { app, BrowserWindow, ipcMain } = require('electron');

const POS_APP_URL = process.env.POS_APP_URL || 'https://demo.nsmlimited.com';

function createMainWindow() {
  const mainWindow = new BrowserWindow({
    width: 1280,
    height: 800,
    show: false,
    webPreferences: {
      preload: path.join(__dirname, 'preload.js'),
      contextIsolation: true,
      nodeIntegration: false,
      sandbox: true,
    },
  });

  mainWindow.once('ready-to-show', () => mainWindow.show());
  mainWindow.loadURL(POS_APP_URL);
  return mainWindow;
}

ipcMain.handle('pos:list-printers', async (event) => {
  return event.sender.getPrintersAsync();
});

ipcMain.handle('pos:print-receipt', async (_event, { html, deviceName = '' }) => {
  if (!html || typeof html !== 'string') {
    return { ok: false, error: 'Receipt HTML payload is required.' };
  }

  const printWindow = new BrowserWindow({
    show: false,
    webPreferences: { contextIsolation: true, nodeIntegration: false, sandbox: true },
  });

  try {
    await printWindow.loadURL(`data:text/html;charset=utf-8,${encodeURIComponent(html)}`);
    return await new Promise((resolve) => {
      printWindow.webContents.print(
        {
          silent: true,
          printBackground: true,
          deviceName,
          margins: { marginType: 'none' },
        },
        (success, failureReason) => {
          resolve(success ? { ok: true } : { ok: false, error: failureReason || 'Print failed' });
        }
      );
    });
  } finally {
    if (!printWindow.isDestroyed()) {
      printWindow.close();
    }
  }
});

app.whenReady().then(() => {
  createMainWindow();
  app.on('activate', () => {
    if (BrowserWindow.getAllWindows().length === 0) {
      createMainWindow();
    }
  });
});

app.on('window-all-closed', () => {
  if (process.platform !== 'darwin') {
    app.quit();
  }
});
