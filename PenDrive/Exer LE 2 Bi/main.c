#include <stdio.h>
#include <stdlib.h>



int main(int argc, char *argv[]) {
	
	float  cont,valor, valor1, soma,soma2, soma3, prazo, r;
	int n1;
	
	for (cont = 1;cont<=2;cont++){
		
		printf("Digite se a compra foi paga a vista digite 1, se foi parcelado digite 2\n ");
		scanf("%i",&n1);	
		printf("digite o valor da compra\n ");
		scanf("%f",&valor);
		
	 if
	 (n1 == 2){
	 	printf("Foi parcelado em quantas vezes?\n");
		 scanf("%f",&prazo);
		 
		 valor1 = valor /prazo; 	 
		 soma = valor1+soma;
		 		 	
	 }
	
	 
	 	if	 (n1 == 1)
		 {	
		 soma2 = valor +soma2;
		 
		 printf ("%f", soma);
	 	} 
	
}
	soma3= soma2+soma;
	printf ("Valor das compras parceladas e %.2f\n", soma);
	printf ("Valor das compras a vista e %.2f\n", soma2);
	printf ("Valor total das compras  e %.2f\n", soma3);
		
			
	return 0;
}
