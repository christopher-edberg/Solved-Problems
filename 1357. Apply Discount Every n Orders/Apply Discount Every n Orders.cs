public class Cashier {
    private int n;
    private int discount;
    private int count;
    private Dictionary<int,int> price;
    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.n = n;
        this.discount = discount;
        this.price = new Dictionary<int,int>();
        for(int i =0; i<products.Length; i++)
            price[products[i]] = prices[i];
        

    }
    
    public double GetBill(int[] product, int[] amount) {
        count++;
        double cost = 0;
        for(int i= 0; i<product.Length; i++)
            cost += price[product[i]]*amount[i];
        
        return count % n == 0 ? cost*((100-discount)/100.0) : cost;
    }
}