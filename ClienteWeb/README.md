# Área web do cliente

Esta pasta contém somente a interface web usada pelos clientes da assistência técnica.

## O que o cliente pode fazer

- Consultar solicitações registradas pela equipe.
- Acompanhar o andamento do reparo.
- Consultar o histórico de serviços.
- Solicitar uma nova avaliação.

A equipe registra e atualiza ordens de serviço pelo aplicativo Windows Forms. O pedido de avaliação feito pelo cliente não cria uma ordem de serviço; a integração desse formulário depende de uma rota própria na API e de JavaScript.

## Arquivos

- index.html: acesso à área do cliente.
- painel.html: solicitações, acompanhamento, histórico e pedido de avaliação.
- styles.css: estilos compartilhados e responsivos.

Os dados no painel são exemplos. Os formulários usam action="#" e ainda não enviam dados.
