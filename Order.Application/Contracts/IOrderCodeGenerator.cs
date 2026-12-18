namespace Order.Application.Contracts;

// gives the code of a new order. The code is only a reference for people ("my order is 4829175036"), it is not a secret.
// Two orders can get the same code with a very small chance: the unique index of the database refuses the second one
// and the use case that creates the order asks for another code
public interface IOrderCodeGenerator
{
    string Generate();
}
