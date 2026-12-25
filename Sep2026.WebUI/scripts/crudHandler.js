const _tableName = "products";
let selectedProductIndex = null;

function loadProducts() {
	const existingProduct = getProductList();
	const products = existingProduct;

	const tbody = $("#product-table-body");
	tbody.empty();

	products.forEach((product, index) => {
		const row = `
                    <tr>
                        <td>${index + 1}</td>
                        <td>${product.name}</td>
                        <td>${product.quantity}</td>
                        <td>
                            <button class="btn btn-danger btn-sm delete-btn" onclick="deleteProduct(${index})">
                                Delete
                            </button>
							<button class="btn btn-warning btn-sm edit-btn" onclick="editProduct(${index})">
								Edit
							</button>
                        </td>
                    </tr>
                `;

		tbody.append(row);
	});
}

//save button
$("#save-btn").click(() => {
	const productName = $("#product-input").val().trim();
	const quantity = $("#product-quantity-input").val();

	if (!productName || quantity <= 0) {
		alert("Please enter a valid product name and quantity.");
		return;
	}

	let productList = getProductList();

	const product = {
		name: productName,
		quantity: quantity
	};
	console.log("selected index in save btn", selectedProductIndex)
	//edit
	if (selectedProductIndex !== null) {
		console.log("edit");
		productList = productList.map((p, index) => {
			if (index === selectedProductIndex)
				return product;
			return p;
		});
		selectedProductIndex = null;
	}
	//add
	else {
		console.log("add");
		productList.push(product);
	}


	localStorage.setItem(_tableName, JSON.stringify(productList));

	$("#product-input").val("");
	$("#product-quantity-input").val("");

	loadProducts();
});

function editProduct(index) {
	let product = getProduct(index);
	if (!product) return;

	$("#product-input").val(product.name);
	$("#product-quantity-input").val(product.quantity);
	selectedProductIndex = index;
	console.log("selected index", selectedProductIndex);
}
//helper function to get product
function getProduct(index) {
	let productList = getProductList();
	if (productList.length < 1) return;

	return productList[index];
}

function getProductList() {
	let productList = [];
	const json = localStorage.getItem(_tableName);

	if (!json) return;
	productList = JSON.parse(json);
	return productList;
}

//delete product
function deleteProduct(index) {

	let isDelete = confirm("Are you sure you want to delete this product");
	if (!isDelete) return;

	let productList = JSON.parse(localStorage.getItem(_tableName));

	productList.splice(index, 1);
	const productListJson = JSON.stringify(productList);

	localStorage.setItem(_tableName, productListJson);

	loadProducts();
}
// Load existing products when page opens
loadProducts();
