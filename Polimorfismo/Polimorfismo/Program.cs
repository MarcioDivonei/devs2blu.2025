using Polimorfismo.Instrumento;

InstrumentoMusical[] instrumentos =
{
    new Piano(),
    new Tambor(),
    new Violao(),

};

foreach (var item in instrumentos)
{
    item.Tocar();
}
