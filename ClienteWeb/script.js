
//-----------------------------------
document.addEventListener('DOMContentLoaded', async () => {
    const cliente = await GetCliente();
    console.log(cliente);

    var linha = document.createElement('tr');
    cliente.forEach(cliente => {
        linha.dataset.id = cliente.id;

        linha.innerHTML = `
            <td>${cliente.aparelho}</td>
            <td>${cliente.descricao}</td>
            <td>${cliente.valor}</td>
            <td>${cliente.status}</td>
        `;
        document.getElementById('produtos-tabela').appendChild(linha);
    })
})



async function GetCliente(){
    var token = localStorage.getItem('cliente');
    var response = await fetch('https://localhost:7044/Problema/mostrar', {
        method: 'GET',
        headers: {
             Authorization: `Bearer ${token}`
        }
    });
    var data = await response.json();
    console.log(data);
    return data;
}