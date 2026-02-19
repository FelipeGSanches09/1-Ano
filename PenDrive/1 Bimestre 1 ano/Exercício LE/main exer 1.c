#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
 int ano, idade;
	
	printf ("Digite seu ano:\n");
	scanf ("%i",&ano);
	
	idade= 2025- ano;
	printf ("Sua idade:%i\n", idade);
	
	
	if (idade<=16)
	{
		printf ("Pode votar\n");
		
	}	
	else{
		printf ("Nao pode votar\n");
	}
	
	if (idade>= 18)
	{
		
		printf ("Pode tirar a carteira de habilitacao\n");
	 
	}
	else
	{
		printf ("Nao pde tirar carteira de habilitacao\n");
	}




	return 0;
}
