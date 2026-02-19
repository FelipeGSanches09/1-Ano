#include <stdio.h>
#include <stdlib.h>
int main(int argc, char *argv[]) {
	int cont,nota[16],media;
	cont=0;
	printf("Digite 15 notas:\n");
	while(cont<=14){
		scanf("%d",&nota[cont]);
		nota[15]=nota[cont]+nota[15];
		cont++;
	}
	media=nota[15]/15;
	printf("A media das notas: %d", media);
	
	return 0;
}
