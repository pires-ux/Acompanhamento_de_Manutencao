
//-----------------------------------
async function GetCliente(){
    var response = await fetch('https://localhost:7044/Cliente', {
        method: 'GET',
        headers: {
            'Content-Type': 'application/json'
        }
    });
    var data = await response.json();
    console.log(data);
    return data;
}