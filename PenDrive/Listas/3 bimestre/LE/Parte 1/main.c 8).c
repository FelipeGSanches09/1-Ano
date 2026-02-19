#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int valor[6],cont;
	printf("Digite 6 valores: \n");
	for (cont=0;cont<=5;cont++){
		scanf("%d",&valor[cont]);	
		
	}
		printf("seus 6 valores invertidos: \n");
		for(cont=5;cont>=0;cont--){
			printf("%d \n", valor[cont]);
		}
	
	return 0;
}
