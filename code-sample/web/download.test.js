import assert from 'node:assert/strict';
import { resolveObjectURL } from 'node:buffer';
import { afterEach, beforeEach, mock, test } from 'node:test';
import { download } from './download.js';

const clicked = [];

beforeEach(() => {
  clicked.length = 0;
  mock.timers.enable({ apis: ['setTimeout'] });
  globalThis.document = {
    createElement: () => ({
      click() {
        clicked.push(this);
      },
    }),
  };
});

afterEach(() => {
  mock.timers.reset();
  delete globalThis.document;
});

test('the file has the same bytes, the right type and the given name', async () => {
  const bytes = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10, 0, 255]);

  download('Anna.png', 'image/png', bytes.toString('base64'));

  assert.equal(clicked.length, 1);
  assert.equal(clicked[0].download, 'Anna.png');
  const file = resolveObjectURL(clicked[0].href);
  assert.equal(file.type, 'image/png');
  assert.deepEqual(Buffer.from(await file.arrayBuffer()), bytes);
});

test('the memory is released after the download has started', () => {
  download('Anna.png', 'image/png', 'AAAA');
  assert.ok(resolveObjectURL(clicked[0].href));

  mock.timers.tick(1000);
  assert.equal(resolveObjectURL(clicked[0].href), undefined);
});
