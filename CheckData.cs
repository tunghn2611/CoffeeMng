using System;
using System.Data.SqlClient;

class Program
{
    static void Main()
    {
        string cs = "Server=(localdb)\\mssqllocaldb;Database=CoffeeShopDB;Trusted_Connection=True;";
        using (SqlConnection con = new SqlConnection(cs))
        {
            con.Open();
            try {
                SqlCommand cmd = new SqlCommand(@"
                    SELECT COUNT(*)
                    FROM BILL_INFO bi
                    INNER JOIN BILL               b  ON bi.BILL_ID = b.BILL_ID
                    INNER JOIN PRODUCT_INGREDIENT pi ON bi.PRO_ID  = pi.PRO_ID
                    INNER JOIN INGREDIENT         i  ON pi.ING_ID  = i.ING_ID
                    WHERE b.CREATE_AT  >= '2026-02-27'
                      AND b.CREATE_AT  <= '2026-02-28'
                      AND bi.IS_DELETED = 0
                      AND b.IS_DELETED  = 0
                ", con);
                int count = (int)cmd.ExecuteScalar();
                Console.WriteLine("Number of resulting ingredients used today: " + count);

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM BILL WHERE CREATE_AT >= '2026-02-27'", con);
                Console.WriteLine("Number of bills today: " + (int)cmd2.ExecuteScalar());

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM INGREDIENT", con);
                Console.WriteLine("Total Inventory Items: " + (int)cmd3.ExecuteScalar());
            } catch (Exception ex) {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}
