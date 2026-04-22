import express, { json } from "express";
import db from "./data/database.js";

const PORT = 3242

const app = express();
app.use(json());

app.get("/all", (req, res) => {
    const all = db.prepare("SELECT * FROM games").all();
    return res.status(200).json(all);
});

app.get("/:id" , (req, res) => {
    const that = db.prepare("SELECT * FROM games WHERE id = ?").get(+req.params.id);
    if (!that)
        return res.status(404).json({"message": "Not found"});
    return res.status(200).json(that);
});

app.post("/add", (req, res) => {
    const {GameName, OrderDate, ExpirationDate, Price} = req.body;
    if (!GameName || !OrderDate || !ExpirationDate || !Price)
        return res.status(400).json({"message": "Bad request"});
    db.prepare("INSERT INTO games (GameName, OrderDate, ExpirationDate, Price) VALUES (?,?,?,?)").run(GameName, OrderDate, ExpirationDate, Price);
    return res.status(201).json({"message": "Created"});
});

app.put("/update/:id", (req, res) => {
    const id = +req.params.id;
    const {GameName, OrderDate, ExpirationDate, Price} = req.body;
    if (!GameName || !OrderDate || !ExpirationDate || !Price)
        return res.status(400).json({"message": "Bad request"});
    const that = db.prepare("SELECT * FROM games WHERE id = ?").get(id);
    if (!that)
        return res.status(404).json({"message": "Not found"});
    db.prepare("UPDATE games SET GameName = ?, OrderDate = ?, ExpirationDate = ?, Price = ? WHERE id = ?").run(GameName, OrderDate, ExpirationDate, Price, id);
    return res.status(200).json({"message": "updated"});
});

app.delete("/delete/:id", (req, res) => {
    const id = +req.params.id;
    const that = db.prepare("SELECT * FROM games WHERE id = ?").get(id);
    if (!that)
        return res.status(404).json({"message": "Not found"});
    db.prepare("DELETE FROM games WHERE id = ?").run(id);
    return res.status(200).json({"message":"deleted"});
});

app.listen(PORT, () => {
    console.log("server run");
});