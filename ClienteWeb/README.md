# Área do cliente

Interface estática criada com HTML e CSS. Não há JavaScript nesta pasta. Os formulários e as informações do painel são uma base visual para a integração que será adicionada depois.

## Páginas

- index.html: acesso do cliente usando e-mail.
- painel.html: acompanhamento de ordens, histórico de exemplo e formulário de nova solicitação.
- styles.css: estilos responsivos compartilhados.

## Integração com a API existente

- O acesso indica POST /Cliente/login. A API atual recebe um objeto com email, mas responde apenas com uma mensagem genérica de sucesso. Para carregar as ordens do cliente com segurança, será necessário que o login também forneça uma identificação do cliente e uma sessão/token.
- O acompanhamento pode usar GET /Problema/{idcliente}. Hoje a resposta contém Aparelho, Descricao, Valor e Status; ela não inclui o identificador nem a data da ordem.
- O formulário de solicitação indica POST /Problema/criar. A ordem precisa ser associada a um ClienteId; o JavaScript poderá obter esse valor após a autenticação. A API também define data, status e valor na ordem, então alinhe o payload e os valores iniciais com o backend antes de conectar o envio.

Os atributos data-endpoint e os nomes dos campos servem como referências para a integração futura. Os formulários ainda usam action=# e não enviam dados à API.

