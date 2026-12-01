# Área do cliente

Interface estática criada com HTML e CSS. Não há JavaScript nesta pasta. O painel mostra exemplos visuais e ainda não carrega informações da API.

## Páginas

- index.html: acesso do cliente usando o e-mail cadastrado pela loja.
- painel.html: acompanhamento do reparo, histórico de exemplo e etapas do conserto.
- styles.css: estilos responsivos compartilhados.

## Fluxo previsto

A loja registra a ordem de serviço quando recebe o aparelho e atualiza seu status. O cliente acessa este portal para acompanhar o andamento e consultar reparos anteriores. A tela do cliente não cria ordens de serviço.

Na integração futura, o login poderá chamar POST /Cliente/login e o painel poderá consultar GET /Problema/{idcliente}. Atualmente o login recebe apenas e-mail e retorna uma mensagem genérica, sem o identificador do cliente ou uma sessão/token. A consulta de ordens retorna Aparelho, Descricao, Valor e Status, sem ID nem data.

As ordens continuam sendo criadas pela equipe da loja, usando o fluxo interno e a API correspondente. Os formulários de acesso ainda usam action=# como referência visual e não enviam dados.

