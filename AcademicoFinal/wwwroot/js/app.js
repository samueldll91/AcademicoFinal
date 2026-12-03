// Se o front estiver dentro do wwwroot da API, deixe vazio (mesma origem).
// Se abrir de outro lugar (ex.: Live Server), coloque a URL da API: "https://localhost:7080"
const API_URL = "";
const CHAVE_TOKEN = "token_academico";

const $ = (id) => document.getElementById(id);

const cache = { turmas: [], professores: [] };
const estado = { aba: "turmas", editando: null };

/* ---------- Opções fixas das turmas ---------- */
const SERIES_POR_NIVEL = {
  "Educação infantil": ["Maternal", "Pré I", "Pré II"],
  "Ensino fundamental": ["1º ano", "2º ano", "3º ano", "4º ano", "5º ano", "6º ano", "7º ano", "8º ano", "9º ano"],
  "Ensino médio": ["1ª série", "2ª série", "3ª série"]
};

const TURNOS = ["Manhã", "Tarde", "Noite", "Integral"];

const comoOpcoes = (lista) => lista.map((v) => ({ valor: v, texto: v }));

/* ---------- Rótulos ---------- */
function rotuloTurma(id) {
  const t = cache.turmas.find((x) => x.id === id);
  return t ? `${t.serie}, ${t.turno} (${t.nivelEnsino})` : `Turma ${id}`;
}

function rotuloProfessor(id) {
  const p = cache.professores.find((x) => x.id === id);
  return p ? `${p.nome} (${p.matricula})` : `Professor ${id}`;
}

const moeda = new Intl.NumberFormat("pt-BR", { style: "currency", currency: "BRL" });

const opcoesTurmas = () => cache.turmas.map((t) => ({ valor: t.id, texto: rotuloTurma(t.id) }));
const opcoesProfessores = () => cache.professores.map((p) => ({ valor: p.id, texto: rotuloProfessor(p.id) }));

/* ---------- Configuração das telas ---------- */
const entidades = {
  turmas: {
    titulo: "Turmas",
    tituloNovo: "Nova turma",
    tituloEditar: "Editar turma",
    endpoint: "/api/Turmas",
    chave: (r) => r.id,
    campos: [
      {
        nome: "nivelEnsino",
        label: "Nível de ensino",
        tipo: "select",
        opcoes: () => comoOpcoes(Object.keys(SERIES_POR_NIVEL))
      },
      {
        nome: "serie",
        label: "Série",
        tipo: "select",
        dependeDe: "nivelEnsino",
        aguardando: "Escolha o nível primeiro",
        opcoes: (valores) => comoOpcoes(SERIES_POR_NIVEL[valores.nivelEnsino] || [])
      },
      {
        nome: "turno",
        label: "Turno",
        tipo: "select",
        opcoes: () => comoOpcoes(TURNOS)
      }
    ],
    colunas: [
      { titulo: "Id", valor: (r) => r.id },
      { titulo: "Nível de ensino", valor: (r) => r.nivelEnsino },
      { titulo: "Série", valor: (r) => r.serie },
      { titulo: "Turno", valor: (r) => r.turno }
    ]
  },

  alunos: {
    titulo: "Alunos",
    tituloNovo: "Novo aluno",
    tituloEditar: "Editar aluno",
    endpoint: "/api/Alunos",
    chave: (r) => r.id,
    campos: [
      { nome: "nome", label: "Nome", tipo: "text", maximo: 50, exemplo: "Maria Santos" },
      { nome: "matricula", label: "Matrícula", tipo: "text", maximo: 50, exemplo: "A004" },
      { nome: "turmaId", label: "Turma", tipo: "select", numerico: true, opcoes: opcoesTurmas }
    ],
    colunas: [
      { titulo: "Id", valor: (r) => r.id },
      { titulo: "Nome", valor: (r) => r.nome },
      { titulo: "Matrícula", valor: (r) => r.matricula },
      { titulo: "Turma", valor: (r) => rotuloTurma(r.turmaId) }
    ]
  },

  professores: {
    titulo: "Professores",
    tituloNovo: "Novo professor",
    tituloEditar: "Editar professor",
    endpoint: "/api/Professores",
    chave: (r) => r.id,
    campos: [
      { nome: "matricula", label: "Matrícula", tipo: "text", maximo: 50, exemplo: "P001" },
      { nome: "nome", label: "Nome", tipo: "text", maximo: 100, exemplo: "Carlos Mendes" },
      { nome: "salario", label: "Salário", tipo: "number", exemplo: "4500" }
    ],
    colunas: [
      { titulo: "Id", valor: (r) => r.id },
      { titulo: "Matrícula", valor: (r) => r.matricula },
      { titulo: "Nome", valor: (r) => r.nome },
      { titulo: "Salário", valor: (r) => moeda.format(r.salario) }
    ]
  },

  vinculos: {
    titulo: "Vínculos entre professores e turmas",
    tituloNovo: "Novo vínculo",
    tituloEditar: "Editar vínculo",
    endpoint: "/api/ProfessorTurmas",
    chave: (r) => `${r.professorId}/${r.turmaId}`,
    semEdicao: true, // a tabela só tem as duas chaves: para trocar, exclui e cria de novo
    campos: [
      { nome: "professorId", label: "Professor", tipo: "select", numerico: true, opcoes: opcoesProfessores },
      { nome: "turmaId", label: "Turma", tipo: "select", numerico: true, opcoes: opcoesTurmas }
    ],
    colunas: [
      { titulo: "Professor", valor: (r) => rotuloProfessor(r.professorId) },
      { titulo: "Turma", valor: (r) => rotuloTurma(r.turmaId) }
    ]
  }
};

/* ---------- Comunicação com a API ---------- */
function obterToken() {
  return sessionStorage.getItem(CHAVE_TOKEN);
}

function extrairMensagem(dados, status) {
  if (typeof dados === "string" && dados) return dados;
  if (dados && dados.errors) {
    const primeira = Object.values(dados.errors)[0];
    if (primeira && primeira[0]) return primeira[0];
  }
  if (status === 403) return "Você não tem permissão para essa ação.";
  return `Não foi possível concluir a operação (erro ${status}).`;
}

async function api(caminho, opcoes = {}) {
  let resp;
  try {
    resp = await fetch(API_URL + caminho, {
      ...opcoes,
      headers: {
        "Content-Type": "application/json",
        Authorization: "Bearer " + obterToken()
      }
    });
  } catch {
    throw new Error("Não foi possível conectar à API. Verifique se ela está rodando.");
  }

  if (resp.status === 401) {
    sair("Token inválido ou expirado. Gere um novo no Swagger e cole aqui.");
    const erro = new Error("401");
    erro.silencioso = true;
    throw erro;
  }

  const texto = await resp.text();
  let dados = texto;
  try {
    dados = texto ? JSON.parse(texto) : null;
  } catch {
    // resposta em texto simples (ex.: "Turma criada com sucesso")
  }

  if (!resp.ok) throw new Error(extrairMensagem(dados, resp.status));
  return dados;
}

/* ---------- Mensagens ---------- */
function mostrarMsg(texto, tipo) {
  const el = $("msg");
  el.textContent = texto;
  el.className = "msg " + tipo;
  el.hidden = false;
}

function limparMsg() {
  $("msg").hidden = true;
}

function mostrarErroToken(texto) {
  const el = $("erro-token");
  el.textContent = texto;
  el.hidden = false;
}

/* ---------- Token ---------- */
function limparToken(valor) {
  let t = valor.trim();
  try {
    const obj = JSON.parse(t);
    if (obj && obj.token) t = obj.token; // colou o JSON inteiro da resposta
  } catch {
    // não era JSON, segue como texto
  }
  return t.replace(/^"|"$/g, "").replace(/^Bearer\s+/i, "").trim();
}

function sair(mensagem) {
  sessionStorage.removeItem(CHAVE_TOKEN);
  $("painel").hidden = true;
  $("tela-token").hidden = false;

  if (mensagem) {
    mostrarErroToken(mensagem);
  } else {
    $("erro-token").hidden = true;
    $("token").value = "";
  }
}

function mostrarPainel() {
  $("erro-token").hidden = true;
  $("tela-token").hidden = true;
  $("painel").hidden = false;
  abrirAba(estado.aba);
}

/* ---------- Abas e lista ---------- */
async function carregarOpcoes() {
  cache.turmas = await api("/api/Turmas");
  cache.professores = await api("/api/Professores");
}

async function carregarLista() {
  await carregarOpcoes();

  let lista;
  if (estado.aba === "turmas") lista = cache.turmas;
  else if (estado.aba === "professores") lista = cache.professores;
  else lista = await api(entidades[estado.aba].endpoint);

  renderTabela(lista);
}

function renderTabela(lista) {
  const ent = entidades[estado.aba];
  const thead = $("tabela").querySelector("thead");
  const tbody = $("tabela").querySelector("tbody");
  thead.replaceChildren();
  tbody.replaceChildren();

  const cabecalho = document.createElement("tr");
  ent.colunas.forEach((c) => {
    const th = document.createElement("th");
    th.textContent = c.titulo;
    cabecalho.appendChild(th);
  });
  const thAcoes = document.createElement("th");
  thAcoes.textContent = "Ações";
  cabecalho.appendChild(thAcoes);
  thead.appendChild(cabecalho);

  if (lista.length === 0) {
    const tr = document.createElement("tr");
    const td = document.createElement("td");
    td.colSpan = ent.colunas.length + 1;
    td.className = "vazio";
    td.textContent = "Nada por aqui ainda. Cadastre o primeiro registro abaixo.";
    tr.appendChild(td);
    tbody.appendChild(tr);
    return;
  }

  lista.forEach((item) => {
    const tr = document.createElement("tr");

    ent.colunas.forEach((c) => {
      const td = document.createElement("td");
      td.textContent = c.valor(item);
      tr.appendChild(td);
    });

    const tdAcoes = document.createElement("td");
    tdAcoes.className = "acoes";

    if (!ent.semEdicao) {
      const editar = document.createElement("button");
      editar.type = "button";
      editar.className = "btn btn-mini";
      editar.textContent = "Editar";
      editar.addEventListener("click", () => {
        limparMsg();
        montarForm(item);
        $("form-dados").scrollIntoView({ behavior: "smooth", block: "center" });
      });
      tdAcoes.appendChild(editar);
    }

    const excluir = document.createElement("button");
    excluir.type = "button";
    excluir.className = "btn btn-mini btn-perigo";
    excluir.textContent = "Excluir";
    excluir.addEventListener("click", () => excluirItem(item));
    tdAcoes.appendChild(excluir);

    tr.appendChild(tdAcoes);
    tbody.appendChild(tr);
  });
}

async function abrirAba(chave) {
  estado.aba = chave;
  estado.editando = null;
  limparMsg();

  document.querySelectorAll(".aba").forEach((b) => {
    if (b.dataset.aba === chave) b.setAttribute("aria-current", "page");
    else b.removeAttribute("aria-current");
  });

  $("titulo-lista").textContent = entidades[chave].titulo;

  try {
    await carregarLista();
    montarForm();
  } catch (e) {
    if (!e.silencioso) mostrarMsg(e.message, "erro");
  }
}

/* ---------- Formulário ---------- */
function preencherSelect(el, campo, valores, valorAtual) {
  el.replaceChildren();

  const vazio = document.createElement("option");
  vazio.value = "";
  vazio.textContent =
    campo.dependeDe && !valores[campo.dependeDe] ? campo.aguardando : "Selecione";
  el.appendChild(vazio);

  campo.opcoes(valores).forEach((o) => {
    const op = document.createElement("option");
    op.value = o.valor;
    op.textContent = o.texto;
    el.appendChild(op);
  });

  const existe = Array.from(el.options).some((op) => op.value === String(valorAtual));
  el.value = existe ? String(valorAtual) : "";
}

function montarForm(item = null) {
  const ent = entidades[estado.aba];
  estado.editando = item;

  $("titulo-form").textContent = item ? ent.tituloEditar : ent.tituloNovo;
  $("btn-salvar").textContent = item ? "Salvar alterações" : "Cadastrar";

  const area = $("campos");
  area.replaceChildren();

  const elementos = {};

  ent.campos.forEach((c) => {
    const bloco = document.createElement("div");

    const label = document.createElement("label");
    label.htmlFor = "campo-" + c.nome;
    label.textContent = c.label;

    let el;
    if (c.tipo === "select") {
      el = document.createElement("select");
    } else {
      el = document.createElement("input");
      el.type = c.tipo;
      if (c.maximo) el.maxLength = c.maximo;
      if (c.tipo === "number") {
        el.step = "0.01";
        el.min = "0";
      }
      if (c.exemplo) el.placeholder = c.exemplo;
    }

    el.id = "campo-" + c.nome;
    el.name = c.nome;
    el.required = true;

    elementos[c.nome] = el;
    bloco.appendChild(label);
    bloco.appendChild(el);
    area.appendChild(bloco);
  });

  // Preenche valores e opções, na ordem dos campos (o campo "pai" vem antes do dependente)
  const valores = {};
  ent.campos.forEach((c) => {
    const inicial = item ? String(item[c.nome] ?? "") : "";
    if (c.tipo === "select") {
      preencherSelect(elementos[c.nome], c, valores, inicial);
    } else {
      elementos[c.nome].value = inicial;
    }
    valores[c.nome] = elementos[c.nome].value;
  });

  // Quando o campo "pai" muda, refaz as opções do dependente
  ent.campos.forEach((c) => {
    if (!c.dependeDe) return;
    elementos[c.dependeDe].addEventListener("change", () => {
      const atuais = {};
      ent.campos.forEach((x) => (atuais[x.nome] = elementos[x.nome].value));
      preencherSelect(elementos[c.nome], c, atuais, "");
    });
  });
}

$("form-dados").addEventListener("submit", async (e) => {
  e.preventDefault();
  const ent = entidades[estado.aba];

  const corpo = {};
  ent.campos.forEach((c) => {
    const valor = $("campo-" + c.nome).value;
    corpo[c.nome] = c.numerico || c.tipo === "number" ? Number(valor) : valor.trim();
  });

  try {
    if (estado.editando) {
      await api(`${ent.endpoint}/${ent.chave(estado.editando)}`, {
        method: "PUT",
        body: JSON.stringify(corpo)
      });
      mostrarMsg("Registro atualizado com sucesso.", "ok");
    } else {
      const resposta = await api(ent.endpoint, { method: "POST", body: JSON.stringify(corpo) });
      mostrarMsg(typeof resposta === "string" ? resposta : "Registro criado com sucesso.", "ok");
    }

    await carregarLista();
    montarForm();
  } catch (err) {
    if (!err.silencioso) mostrarMsg(err.message, "erro");
  }
});

$("btn-limpar").addEventListener("click", () => {
  limparMsg();
  montarForm();
});

/* ---------- Exclusão ---------- */
async function excluirItem(item) {
  if (!confirm("Deseja excluir este registro?")) return;
  const ent = entidades[estado.aba];

  try {
    const resposta = await api(`${ent.endpoint}/${ent.chave(item)}`, { method: "DELETE" });
    mostrarMsg(typeof resposta === "string" ? resposta : "Registro excluído com sucesso.", "ok");
    await carregarLista();
    montarForm();
  } catch (err) {
    if (!err.silencioso) mostrarMsg(err.message, "erro");
  }
}

/* ---------- Eventos iniciais ---------- */
document.querySelectorAll(".aba").forEach((botao) => {
  botao.addEventListener("click", () => abrirAba(botao.dataset.aba));
});

$("btn-trocar").addEventListener("click", () => sair(""));

$("form-token").addEventListener("submit", async (e) => {
  e.preventDefault();
  const token = limparToken($("token").value);

  if (!token) {
    mostrarErroToken("Cole o token para continuar.");
    return;
  }

  sessionStorage.setItem(CHAVE_TOKEN, token);

  try {
    await api("/api/Turmas"); // testa o token
    mostrarPainel();
  } catch (err) {
    if (!err.silencioso) {
      sessionStorage.removeItem(CHAVE_TOKEN);
      mostrarErroToken(err.message);
    }
  }
});

if (obterToken()) {
  mostrarPainel();
}
