#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int valor[6],cont, par;
	printf("Digite 6 valores: \n");
	cont = 0;
	while (cont<=5){
		scanf("%d",&valor[cont]);	
		par = valor[cont] % 2;
		if (par == 0){
			cont = cont +1;
		} else {
			printf ("Digite um numero par\n");
		}
		
	}
		printf("seus 6 valores pares invertidos: \n");
		for(cont=5;cont>=0;cont--){
			printf("%d \n", valor[cont]);
		}
	
	return 0;
}
