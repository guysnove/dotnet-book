async function loadMenu() {
  const status = document.querySelector("#status");
  try {
    const response = await fetch("old-menu.json");
    if (!response.ok) {
      throw new Error(`The server answered ${response.status}`);
    }
    const items = await response.json();

    const list = document.querySelector("#menu");
    for (const item of items) {
      const li = document.createElement("li");
      li.textContent = `${item.name}: €${item.price.toFixed(2)}`;
      list.append(li);
    }
    status.textContent = `${items.length} items`;
  } catch (error) {
    status.textContent = "Sorry, the menu could not be loaded.";
    console.error(error);
  }
}

loadMenu();
console.log("loadMenu() has been called, but the menu has not arrived yet");
