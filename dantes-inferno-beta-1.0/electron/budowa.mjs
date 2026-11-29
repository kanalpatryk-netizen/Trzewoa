// Trzewia.exe (Windows, Electron): kopiuje gotową grę (../trzewia.html po `npm run pack` w dantes-inferno-beta-1.0) i buduje
// dist/Trzewia-dantes-inferno-beta-1.0.exe — przenośny plik, bez instalacji. Ikona: zasoby/ikona.ico (rękawica z obrazy/kursor1.png).
//
//   cd dantes-inferno-beta-1.0 && npm run pack && cd electron && npm install && npm run exe
import { copyFileSync, existsSync, mkdirSync } from 'node:fs';
import { execFileSync } from 'node:child_process';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const tu = dirname(fileURLToPath(import.meta.url));
const gra = join(tu, '..', 'trzewia.html');
if (!existsSync(gra)) { console.error('Najpierw: npm run pack w dantes-inferno-beta-1.0 (brak trzewia.html)'); process.exit(1); }
mkdirSync(join(tu, 'gra'), { recursive: true });
copyFileSync(gra, join(tu, 'gra', 'trzewia.html'));

execFileSync(process.platform === 'win32' ? 'npx.cmd' : 'npx', ['electron-builder', '--win', 'portable', '--x64'], { cwd: tu, stdio: 'inherit' });
console.log(`Gotowe: ${join(tu, 'dist', 'Trzewia-dantes-inferno-beta-1.0.exe')}`);
