const NOME_DB = 'sibinac-pwa';
const VERSAO_DB = 1;

let _dbPromise = null;

function abrirDB() {
  if (_dbPromise) return _dbPromise;

  _dbPromise = new Promise((resolve, reject) => {
    if (!('indexedDB' in window)) {
      reject(new Error('IndexedDB não suportado neste navegador.'));
      return;
    }

    const req = indexedDB.open(NOME_DB, VERSAO_DB);

    req.onupgradeneeded = () => {
      const db = req.result;
      if (!db.objectStoreNames.contains('sessao')) {
        db.createObjectStore('sessao', { keyPath: 'chave' });
      }
      if (!db.objectStoreNames.contains('cache')) {
        db.createObjectStore('cache', { keyPath: 'chave' });
      }
      if (!db.objectStoreNames.contains('pendentes')) {
        db.createObjectStore('pendentes', { keyPath: 'id', autoIncrement: true });
      }
    };

    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });

  return _dbPromise;
}

function transacao(storeName, modo) {
  return abrirDB().then((db) => {
    const tx = db.transaction(storeName, modo);
    return { tx, store: tx.objectStore(storeName) };
  });
}

function pedir(store, modo, chave) {
  return new Promise((resolve, reject) => {
    const req = modo === 'get' ? store.get(chave) : store.getAll();
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });
}

export async function guardarValor(storeName, chave, valor) {
  const { store } = await transacao(storeName, 'readwrite');
  await new Promise((resolve, reject) => {
    const req = store.put({ chave, valor, atualizadoEm: Date.now() });
    req.onsuccess = () => resolve();
    req.onerror = () => reject(req.error);
  });
}

export async function lerValor(storeName, chave) {
  const { store } = await transacao(storeName, 'readonly');
  const registo = await pedir(store, 'get', chave);
  return registo?.valor ?? null;
}

export async function removerValor(storeName, chave) {
  const { store } = await transacao(storeName, 'readwrite');
  await new Promise((resolve, reject) => {
    const req = store.delete(chave);
    req.onsuccess = () => resolve();
    req.onerror = () => reject(req.error);
  });
}

export async function guardarSessao(sessao) {
  await guardarValor('sessao', 'actual', sessao);
}

export async function lerSessao() {
  return lerValor('sessao', 'actual');
}

export async function limparSessao() {
  await removerValor('sessao', 'actual');
}

export async function guardarCache(chave, valor) {
  await guardarValor('cache', chave, valor);
}

export async function lerCache(chave) {
  return lerValor('cache', chave);
}

export async function guardarPendente(tipo, dados) {
  const { store } = await transacao('pendentes', 'readwrite');
  await new Promise((resolve, reject) => {
    const req = store.add({ tipo, dados, criadoEm: Date.now(), sincronizado: false });
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
  });
}

export async function listarPendentes() {
  const { store } = await transacao('pendentes', 'readonly');
  const itens = await pedir(store, 'get');
  return Array.isArray(itens) ? itens : [];
}
