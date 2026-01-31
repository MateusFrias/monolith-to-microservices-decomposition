// load.js
import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend } from 'k6/metrics';

// Base URL da sua API
const BASE_URL = __ENV.BASE_URL || 'https://localhost:44362';

// Métrica customizada para POST Chamados
const postChamado = new Trend('post_chamado_ms', true);

// Configuração do teste
export const options = {
  vus: 5,                 // usuários virtuais simultâneos
  duration: '30s',        // tempo total de execução
  thresholds: {
    http_req_failed: ['rate<0.01'],     // menos de 1% de falhas
    'post_chamado_ms': ['p(95)<800'],   // 95% abaixo de 800ms
  },
};

// Payload com nomes (strings)
const payload = JSON.stringify({
  sistema: "Porta Giratória",
  servico: "Abertura",
  fornecedor: "Fornecedor A3",
  descricao: "Chamado via teste de carga k6",
  itens: [
    { equipamento: "Switch Core - Saguão", quantidade: 10 }
  ]
});

// Cabeçalhos
const params = {
  headers: { 'Content-Type': 'application/json' },
};


export default function () {
  const res = http.post(`${BASE_URL}/api/Chamados`, payload, params);
  postChamado.add(res.timings.duration);

  check(res, {
    'status é 201': r => r.status === 201,
  });

  sleep(0.2); // pequena pausa entre iterações
}
