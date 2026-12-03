
const form = document.querySelector('#form-login');

form.addEventListener('submit', async (event) => {
    event.preventDefault();
    const email = document.querySelector('#email').value;
    const cliente = await Login(email);
    if(cliente !== null){
        window.location.href = 'Tela.html';
        const token = cliente.token;
        localStorage.setItem('cliente', token);
    }
});

async function Login(email){
    var email = { email: email };
    var response = await fetch('https://localhost:7044/Cliente/login', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(email)
    });
    var data = await response.json();

    console.log(data);

    return data;
}

