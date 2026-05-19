const express = require("express")
const dbHandler = require("./dbHandler")
const router = express.Router()

router.post("/fish", async (req, res) => {
    const { type, weight } = req.body
    if (!type || !weight) {
        return res.status(400).send({message: "Wrong arguments"}).end()
    }
    await dbHandler.fish.create({type, weight})
    res.status(201).send({message: "Sikeres létrehozás"}).end()
})

router.get("/fish", async (req, res) => {
    const fishes = await dbHandler.fish.findAll() 
    res.status(200).send(fishes).end()
})

module.exports = router