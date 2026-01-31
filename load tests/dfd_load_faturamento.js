import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';

// Base URL da sua API de microsserviços (ChamadosService)
const BASE_URL = __ENV.BASE_URL || 'https://localhost:44313';

// Métrica customizada para tempo de resposta do POST
const postChamado = new Trend('post_chamado_ms', true);

// Configurações do teste
export const options = {
  vus: 5,                 // usuários virtuais simultâneos
  duration: '30s',        // duração total
  thresholds: {
    http_req_failed: ['rate<0.01'],     // menos de 1% de falhas
    'post_chamado_ms': ['p(95)<800'],   // 95% das requisições abaixo de 800ms
  },
};

// Payload com IDs reais
const payload = JSON.stringify({
  sistemaNome: "Porta Giratória",
  servicoNome: "Abertura",
  fornecedorRazaoSocial: "Fornecedor A3",
  descricao: "Chamado via teste de carga k6",
  itens: [
    { equipamentoNome: "Switch Core - Saguão", quantidade: 10 }
  ]
});

// Cabeçalhos HTTP
const params = {
  headers: { 'Content-Type': 'application/json' },
};

// Função executada por cada VU
export default function () {
  const res = http.post(`${BASE_URL}/api/Chamados`, payload, params);
  postChamado.add(res.timings.duration);

  check(res, {
    'status é 201': r => r.status === 201,
  });

  sleep(0.2); // pausa entre execuções
}
