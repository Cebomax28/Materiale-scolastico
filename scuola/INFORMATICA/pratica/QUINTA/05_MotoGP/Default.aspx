<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="_05_MotoGP_20232024._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main class="container-fluid mt-4">
    <!-- Hero Section -->
    <div class="jumbotron text-center bg-dark text-white py-5 mb-4">
        <h1 class="display-4"><i class="fas fa-motorcycle"></i> Benvenuti nel Portale di Gestione MotoGP!</h1>
        <p class="lead">Esplora informazioni dettagliate sui piloti, circuiti e categorie del MotoGP. Effettua ricerche con filtri avanzati e visualizza statistiche aggiornate.</p>
        <hr class="my-4 bg-light">
        <p>Scopri i dettagli di ogni pilota, le caratteristiche di ogni circuito e utilizza i filtri per trovare facilmente ciò che ti serve.</p>
        <a class="btn btn-primary btn-lg" href="VisualizzaPiloti.aspx" role="button"><i class="fas fa-users"></i> Visualizza Piloti</a>
        <a class="btn btn-danger btn-lg" href="VisualizzaCircuiti.aspx" role="button"><i class="fas fa-road"></i> Visualizza Circuiti</a>
    </div>

    <!-- Sections for Piloti and Circuiti -->
    <div class="row text-center">
        <!-- Piloti Section -->
        <section class="col-md-6 mb-4">
            <div class="card shadow border-0 h-100">
                <div class="card-body">
                    <h2 class="card-title text-primary"><i class="fa-regular fa-face-grin"></i> Gestione Piloti</h2>
                    <p class="card-text">Visualizza e ricerca tra i piloti delle tre categorie (Moto3, Moto2, MotoGP). Filtra per nome, numero, team o nazionalità e scopri le statistiche di ogni stagione.</p>
                    <a class="btn btn-outline-primary" href="RicercaPiloti.aspx" role="button"><i class="fas fa-search"></i> Ricerca Piloti</a>
                </div>
            </div>
        </section>
        
        <!-- Circuiti Section -->
        <section class="col-md-6 mb-4">
            <div class="card shadow border-0 h-100">
                <div class="card-body">
                    <h2 class="card-title text-danger"><i class="fas fa-map-marker-alt"></i> Gestione Circuiti</h2>
                    <p class="card-text">Scopri tutti i circuiti del campionato MotoGP. Filtra per lunghezza, località o categoria e visualizza le caratteristiche tecniche e storiche di ogni tracciato.</p>
                    <a class="btn btn-outline-danger" href="RicercaCircuiti.aspx" role="button"><i class="fas fa-search"></i> Ricerca Circuiti</a>
                </div>
            </div>
        </section>
    </div>

    <!-- Additional Information Section -->
    <div class="row mt-4">
        <!-- Statistic Section -->
        <section class="col-md-4 mb-4">
            <div class="card bg-light text-dark shadow h-100">
                <div class="card-body text-center">
                    <h3 class="card-title"><i class="fas fa-tachometer-alt text-info"></i> Statistiche Campionato</h3>
                    <p>Visualizza i record di velocità, giri veloci e le statistiche di gara di ogni stagione. Analizza le prestazioni dei piloti nelle diverse categorie.</p>
                    <a class="btn btn-info" href="https://www.motogp.com/it/gp-results/2024/aus/motogp/rac/classification" target="_blank"><i class="fas fa-chart-line"></i> Vai a Statistiche</a>
                </div>
            </div>
        </section>

        <!-- Schedule Section -->
        <section class="col-md-4 mb-4">
            <div class="card bg-light text-dark shadow h-100">
                <div class="card-body text-center">
                    <h3 class="card-title"><i class="fas fa-calendar-alt text-success"></i> Calendario Gare</h3>
                    <p>Consulta il calendario delle prossime gare, visualizza date e orari delle qualifiche e delle gare per tutte le tre categorie.</p>
                    <a class="btn btn-success" href="https://www.motogp.com/it/calendar" target="_blank"><i class="fas fa-calendar"></i> Vai al Calendario</a>
                </div>
            </div>
        </section>

        <!-- News Section -->
        <section class="col-md-4 mb-4">
            <div class="card bg-light text-dark shadow h-100">
                <div class="card-body text-center">
                    <h3 class="card-title"><i class="fas fa-newspaper text-warning"></i> Ultime Notizie</h3>
                    <p>Rimani aggiornato con le ultime novità, comunicati stampa e interviste con i protagonisti del MotoGP.</p>
                    <a class="btn btn-warning" href="https://www.motogp.com/it" target="_blank"><i class="fas fa-bullhorn"></i> Vai alle Notizie</a>
                </div>
            </div>
        </section>
    </div>
</main>

</asp:Content>
