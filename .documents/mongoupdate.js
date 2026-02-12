// Rename StockData to VariantData
db.Product.updateMany( {}, { $rename: { "StockData": "VariantData" } } )

// Update Product with new fields
db.Product.find({}).forEach(function(doc) {

    for(var key in doc.VariantData){
        doc.VariantData[key].ManufacturerCode = doc.ManufacturerCode;
        doc.VariantData[key].UnitPrice = doc.UnitPrice;
        doc.VariantData[key].WeightInGram = doc.WeightInGram;
        doc.VariantData[key].QuantityInStock = doc.VariantData[key].Quantity;
        delete doc.VariantData[key].Quantity;
    }
    db.Product.replaceOne({ "_id" : doc._id }, doc);
});

// Update Product by deleting fields
db.Product.find({}).forEach(function(doc){
    
    for(var key in doc.Options) {
        for(var i in doc.Options[key]) {
            delete doc.Options[key][i].MpnSuffix;
            delete doc.Options[key][i].PriceAddition;
            delete doc.Options[key][i].WeightInGramAddition;
        }
    }

    delete doc.ManufacturerCode;
    delete doc.UnitPrice;
    delete doc.WeightInGram;
    
    db.Product.replaceOne({ "_id" : doc._id }, doc);
});

// Remove Country field
db.Customer.updateMany( {}, { $unset: { "DeliveryAddress.Country": "",  "InvoiceAddress.Country": ""} } )
db.Order.updateMany( {}, { $unset: { "DeliveryAddress.Country": "",  "InvoiceAddress.Country": ""} } )

// Set supplier id (Nelson Garden AB)
db.Product.updateMany( {}, { $set: { "SupplierId": "6475ea055d31b13822e5d9c6"} } )

// Set discount to 40 on every product
db.Product.updateMany( {}, { $set: { "Discount": 30}  } )