const {DataTypes, Sequelize} = require("sequelize")

const dbHandler = new Sequelize("fishes", "root", "", 
    {
        host: "127.1.1.1",
        dialect: "mysql"
    })

const table = dbHandler.define("FISH", {
    id: {
        type: DataTypes.INTEGER,
        autoIncrement: true,
        primaryKey: true,
        allowNull: false
    },
    type: {
        type: DataTypes.STRING,
        allowNull: false
    },
    weight: {
        type: DataTypes.DOUBLE,
        allowNull: false
    }
})

exports.fish = table