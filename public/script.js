const list = document.getElementById("UList")
async function GetFishes() {
    const asd = await fetch("127.1.1.1:3000/fish")
    const fishes = asd.json()
    fishes.forEach(element => {
        const item = document.createElement("li")
        item.innerText = element
        list.appendChild(item)
    });
}