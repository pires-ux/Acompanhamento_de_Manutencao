# Área do cliente

Interface estática feita apenas com HTML e CSS. Não há JavaScript nesta pasta. O painel usa dados de exemplo; os formulários ainda não enviam dados.

## Páginas

- index.html: acesso do cliente e atalho para solicitar uma avaliação.
- painel.html: consulta de solicitações, acompanhamento de status, histórico de serviços e pedido de nova avaliação.
- styles.css: estilos responsivos compartilhados.

## Separação dos fluxos

A equipe da assistência técnica cadastra clientes, registra ordens de serviço, atualiza status e consulta os atendimentos. O cliente consulta seus próprios atendimentos e pode enviar um pedido para avaliar um aparelho. Esse pedido não cria uma ordem de serviço nem define status ou orçamento; a equipe registra a OS no fluxo interno depois de receber o aparelho.

A API atual tem POST /Problema/criar para criar uma ordem de serviço. Esse endpoint não deve ser usado como envio direto do formulário do cliente. Para receber pedidos de avaliação, será necessário adicionar uma rota própria na API e conectá-la com JavaScript.

O login atual, POST /Cliente/login, recebe e-mail e responde com uma mensagem genérica, sem ID do cliente ou sessão/token. A consulta GET /Problema/{idcliente} retorna Aparelho, Descricao, Valor e Status, sem ID nem data. Esses pontos precisam ser considerados para carregar os dados da conta.

Os formulários usam action=# como marcador e ainda não enviam dados.

