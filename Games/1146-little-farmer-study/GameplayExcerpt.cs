// 小小农场主 · Little Farmer Study · GameManager.OnCustomerBought
// 实际售出数量大于零的交易按单价乘数量入账，同时记录生成的经验。
private void OnCustomerBought(Customer customer, Product product, int amount)
{
    if (amount == 0) {
        _thinkingBalloons.Create(product.Type, customer.AttachedPoint);
        _transactionDialog.LogOutofStock(product.Type.ToString());
    }
    else
    {
        var price = Market.GetPrice(product.Type, product.IngredientCount);
        var total = amount * price;
            Vault.Coin += total;
        var exp = _levelDialog.GenerateExp();

        _floatingAmounts.Create(Currency.Coin, total, customer.AttachedPoint.position);
        _transactionDialog.LogSold(product.Type.ToString(), amount, exp: exp, coin: total);
    }
}
