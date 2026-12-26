// Ask the backend for the products, then show each one with an "Add to cart" button.
let cartCount = 0;

async function loadProducts() {
  const response = await fetch("/api/products");
  const products = await response.json();
  const list = document.getElementById("product-list");
  list.innerHTML = "";
  for (const product of products) {
    const item = document.createElement("li");
    const name = document.createElement("h3");
    name.textContent = product.name;
    const price = document.createElement("p");
    price.textContent = "$" + product.price.toFixed(2);
    const button = document.createElement("button");
    button.textContent = "Add to cart";
    button.addEventListener("click", () => {
      cartCount = cartCount + 1;
      document.getElementById("cart").textContent = `Cart: ${cartCount} items`;
    });
    item.append(name, price, button);
    list.appendChild(item);
  }
}

loadProducts();
