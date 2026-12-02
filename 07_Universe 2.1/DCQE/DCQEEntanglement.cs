internal class DCQEEntanglement(SignalPhoton signalPhoton, IdlerPhoton idlerPhoton, Slit chosenSlit) : Entanglement([signalPhoton, idlerPhoton]) {
    public readonly SignalPhoton SignalPhoton = signalPhoton;
    public readonly IdlerPhoton IdlerPhoton = idlerPhoton;
    public readonly Slit ChosenSlit = chosenSlit;
}