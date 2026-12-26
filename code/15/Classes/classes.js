class MenuItem {
  constructor(name, priceCents) {
    this.name = name;
    this.priceCents = priceCents;
  }

  get price() {
    return `€${(this.priceCents / 100).toFixed(2)}`;
  }

  toString() {
    return `${this.name} (${this.price})`;
  }
}

class Drink extends MenuItem {
  constructor(name, priceCents, hot) {
    super(name, priceCents);
    this.hot = hot;
  }

  toString() {
    return `${super.toString()}${this.hot ? ", served hot" : ""}`;
  }
}

const cake = new MenuItem("Lemon tart", 350);
const coffee = new Drink("Coffee", 220, true);
console.log(cake.price);
console.log(String(cake));
console.log(`${coffee}`);
console.log(coffee instanceof MenuItem);
